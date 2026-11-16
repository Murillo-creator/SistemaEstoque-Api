# Sistema de Estoque

Sistema full-stack de controle de estoque: **biblioteca de validação (NuGet) + API ASP.NET Core (EF Core, SQLite, JWT) + front-end Angular**.
Segue o estilo do projeto de Aluno visto em sala: Controllers → Servicos → Repositorios, com as regras de formato na biblioteca.

## Integrantes

| Nome | RA |
|---|---|
| Ana Carolina Morato | 2520819 |
| Barbabá Rocha da Cunha | 2501201 |
| Deyvid Carvvalho | 2506142 |
| Kaun Fernando Gomes | 2525302 |
| Larissa Regina Correa | 2508341 |
| Murillo de Lima Freitas | 2508097 |
| Rayca Fernandes Oliveira | 2502868 |

## Cenário

Uma loja organiza seus produtos em **categorias** e controla a quantidade de cada produto em estoque.
O usuário faz login, mantém categorias e produtos e consulta um relatório com o valor do estoque e os produtos com estoque baixo.
O domínio tem somente **duas entidades**: `Categoria` e `Produto` (uma categoria possui vários produtos).

## Regras de negócio

| # | Regra | Onde |
|---|---|---|
| RN1 | Não pode haver duas categorias com o mesmo nome (sem diferenciar maiúsculas) | `CategoriaServico` |
| RN2 | Categoria com produtos vinculados **não pode ser excluída** (HTTP 400 com mensagem) | `CategoriaServico.RemoverAsync` |
| RN3 | Ao criar ou atualizar um produto, a categoria informada precisa existir (HTTP 400) | `ProdutoServico` |
| RN4 | Consultas (GET) são públicas; escrita (POST, PUT, DELETE) exige token JWT | `[Authorize]` nos controllers |
| RN5 | Relatório: total de produtos, soma das quantidades, valor total (`Preco × QuantidadeEstoque`) e produtos com `QuantidadeEstoque ≤ 5` (limite em `Estoque:LimiteEstoqueBaixo`) | `RelatorioServico` |

Regras de **validação** (formato dos dados) ficam na biblioteca `Estoque.Validacao`:
nome da categoria (3–50), descrição (opcional, até 200), nome do produto (3–100), preço (> 0 e até 1.000.000) e quantidade (0 a 1.000.000).

## Mapeamento das entidades

| Entidade | Campo | Tipo | Obrigatório | Observação / relacionamento |
|---|---|---|---|---|
| **Categoria** | `Id` | int | sim (PK) | gerado pelo banco |
| | `Nome` | string | sim | 3–50 caracteres, único |
| | `Descricao` | string | não | até 200 caracteres |
| **Produto** | `Id` | int | sim (PK) | gerado pelo banco |
| | `Nome` | string | sim | 3–100 caracteres |
| | `Preco` | decimal | sim | maior que 0 |
| | `QuantidadeEstoque` | int | sim | maior ou igual a 0 |
| | `CategoriaId` | int | sim (FK) | **N:1** → `Categoria.Id` (1 Categoria possui N Produtos); `DeleteBehavior.Restrict` |

## Rastreabilidade dos requisitos

| Req. | Projeto / pasta | Arquivo | Classe / método / componente |
|---|---|---|---|
| **R1** Class Library (≥ 5 regras, ≥ 2 entidades) | `backend/Estoque.Validacao` | `ValidadorProduto.cs`, `ValidadorCategoria.cs` | `ValidadorProduto.ValidarNome/ValidarPreco/ValidarQuantidade`, `ValidadorCategoria.ValidarNome/ValidarDescricao` (5 regras, 2 entidades; sem dependência de ASP.NET/EF) |
| **R2** Testes xUnit | `backend/Estoque.Validacao.Testes` | `ValidadorProdutoTestes.cs`, `ValidadorCategoriaTestes.cs` | 14 métodos (35 casos) em Arrange-Act-Assert; `[Theory]`+`[InlineData]` em `ValidarNome_DeveRetornarEsperado`, `ValidarPreco_DeveRetornarEsperado`, `ValidarQuantidade_DeveRetornarEsperado` |
| **R3** NuGet + SemVer | `backend/FeedNuGetLocal`, `backend/Estoque.Api` | `backend/nuget.config`, `FeedNuGetLocal/Estoque.Validacao.1.0.0.nupkg` e `...1.1.0.nupkg`, `Estoque.Api/Estoque.Api.csproj`, `scripts/publicar-feed.*` | `<PackageReference Include="Estoque.Validacao" Version="1.1.0" />` (nunca `ProjectReference`). 1.0.0 = `ValidadorProduto`; 1.1.0 = + `ValidadorCategoria` (recurso novo compatível → MINOR). Detalhes em [`FeedNuGetLocal/LEIA-ME.md`](backend/FeedNuGetLocal/LEIA-ME.md) |
| **R4** Web API + injeção de dependência | `backend/Estoque.Api` | `Program.cs`, `Controllers/*.cs`, `Servicos/*.cs`, `Repositorios/*.cs`, `Interfaces/*.cs` | `builder.Services.AddScoped<IProdutoServico, ProdutoServico>()` e demais registros em `Program.cs`; controllers recebem o serviço no construtor e não têm regra de negócio |
| **R5** EF Core Code First + Migrations (SQLite) | `backend/Estoque.Api` | `Dados/EstoqueDbContext.cs`, `Modelos/Categoria.cs`, `Modelos/Produto.cs`, `Migrations/` | `OnModelCreating` (1:N Categoria → Produtos). Migrations: `CriacaoInicial` e `AdicionarDescricaoCategoria` (evolução do modelo). `Program.cs` aplica com `Database.MigrateAsync()` |
| **R6** CRUD + status HTTP | `backend/Estoque.Api` | `Controllers/CategoriaController.cs`, `Controllers/ProdutoController.cs` | `Listar`/`BuscarPorId` 200 · `Cadastrar` 201 + `Location` (`CreatedAtAction`) · `Atualizar` 200 · `Remover` 204 · validação e categoria com produtos 400 · id inexistente 404 · sem token 401 |
| **R7** JWT | `backend/Estoque.Api` | `Controllers/AuthController.cs`, `Servicos/AutenticacaoServico.cs`, `Servicos/JwtServico.cs`, `Program.cs`, `appsettings.json` | `AuthController.Login`, `JwtServico.GerarToken` (expira em `Jwt:ExpiracaoMinutos` = 60), `AddJwtBearer` em `Program.cs`, `[Authorize]` nos POST/PUT/DELETE; usuário vindo de `UsuarioPadrao` (sem tabela) |
| **R8** Angular standalone | `frontend/src/app` | `paginas/categorias/`, `paginas/produtos/`, `paginas/relatorio/`, `servicos/*.ts` | `Categorias`, `Produtos` (lista, cadastro, edição, exclusão; select de categorias vindo da API; coluna da categoria; filtro por categoria) e `Relatorio`, todos via `HttpClient` |
| **R9** Integração front ↔ back | `frontend/src/app` e `backend/Estoque.Api` | `paginas/login/login.ts`, `interceptors/token-interceptor.ts`, `guardas/auth-guard.ts`, `utilitarios/erros.ts`, `Program.cs` | `Login`, `tokenInterceptor` (anexa o Bearer), `authGuard` (bloqueia rotas), CORS `PoliticaFrontEnd` (http://localhost:4200), `extrairMensagens` (mostra os 400 na tela) |
| Seed e relatório | `backend/Estoque.Api` | `Dados/EstoqueDbSeed.cs`, `Servicos/RelatorioServico.cs` | `EstoqueDbSeed.SemearAsync` (idempotente, só insere o que falta); `RelatorioServico.GerarRelatorioEstoqueAsync` |

## Login de demonstração

| Usuário | Senha |
|---|---|
| `admin` | `admin123` |

Credenciais de demonstração em `backend/Estoque.Api/appsettings.json` (`UsuarioPadrao`). Não há tabela de usuários.

## URLs locais

| O quê | URL |
|---|---|
| API | http://localhost:5128 |
| Swagger | http://localhost:5128/swagger |
| Front-end | http://localhost:4200 |

## Como executar do zero

**Pré-requisitos:** .NET SDK 10, Node.js 22 (ou 20.19+) com npm e a ferramenta `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

```bash
# 0) Gere o feed NuGet (só se backend/FeedNuGetLocal estiver sem os .nupkg)
#    Git Bash/Linux/macOS: ./scripts/publicar-feed.sh   |   PowerShell: .\scripts\publicar-feed.ps1

# Terminal 1 - back-end (pasta raiz do repositório)
cd backend
dotnet restore SistemaEstoque.sln
dotnet build SistemaEstoque.sln
dotnet test Estoque.Validacao.Testes/Estoque.Validacao.Testes.csproj

cd Estoque.Api
dotnet ef database update      # opcional: a API também aplica as migrations ao iniciar
dotnet run                     # http://localhost:5128

# Terminal 2 - front-end (pasta raiz do repositório)
cd frontend
npm install
npx ng build                   # build de produção
npx ng serve                   # http://localhost:4200
```

O banco é o arquivo `backend/Estoque.Api/estoque.db`; os dados sobrevivem ao reinício da API.
Para voltar ao estado inicial, apague `estoque.db` (e `-shm`/`-wal`) e suba a API de novo.

## Documentação

| Arquivo | Conteúdo |
|---|---|
| [`docs/arquitetura.md`](docs/arquitetura.md) | Camadas, fluxo entre Angular, API e banco, e o relacionamento Categoria 1:N Produto |
| [`docs/api-referencia.md`](docs/api-referencia.md) | Cada endpoint, exemplos de requisição/resposta, validações e status HTTP |
| [`docs/guia-alteracoes.md`](docs/guia-alteracoes.md) | Passo a passo de algumas alterações |
