# Arquitetura

## 1. Visão geral: do navegador ao banco

```mermaid
flowchart TB
    subgraph Front["Angular (http://localhost:4200)"]
        Paginas["Páginas<br/>login, produtos, categorias, relatório"]
        Servicos["Serviços HttpClient<br/>ProdutoServico, CategoriaServico, ..."]
        Interceptor["tokenInterceptor<br/>anexa o JWT"]
        Guarda["authGuard<br/>bloqueia rotas sem login"]
        Paginas --> Servicos --> Interceptor
        Guarda -. protege .-> Paginas
    end

    subgraph Api["Estoque.Api (http://localhost:5128)"]
        Controllers["Controllers<br/>recebem a requisição<br/>e devolvem o status HTTP"]
        SrvApi["Servicos<br/>regras de negócio"]
        ValSrv["*ValidacaoServico<br/>chamam a biblioteca"]
        Repos["Repositorios<br/>consultas e gravações"]
        Ctx["EstoqueDbContext<br/>(EF Core)"]
        Controllers --> SrvApi
        SrvApi --> ValSrv
        SrvApi --> Repos --> Ctx
    end

    Lib["Estoque.Validacao 1.1.0<br/>(pacote NuGet)<br/>regras de validação"]
    Db[("SQLite<br/>estoque.db")]

    Interceptor -- "HTTP + JSON (CORS)" --> Controllers
    ValSrv --> Lib
    Ctx --> Db
```

| Camada | Pasta | Responsabilidade | Pode ter regra? |
|---|---|---|---|
| Controller | `Estoque.Api/Controllers` | Recebe a requisição, chama o Service e traduz o resultado em status HTTP | **Não** |
| Service | `Estoque.Api/Servicos` | Regras de negócio (categoria existe, nome único, categoria com produtos, relatório) | **Sim** |
| `*ValidacaoServico` | `Estoque.Api/Servicos` | Chama a biblioteca e monta a lista de mensagens de erro | Só validação |
| Repositório | `Estoque.Api/Repositorios` | Consulta e grava no banco pelo `EstoqueDbContext` | Não |
| Interfaces | `Estoque.Api/Interfaces` | Contratos usados na injeção de dependência | — |
| Dados | `Estoque.Api/Dados` | `EstoqueDbContext` e `EstoqueDbSeed` (carga inicial) | — |
| Modelos | `Estoque.Api/Modelos` | Entidades (`Categoria`, `Produto`), DTOs (`Dtos/`) e enums | — |
| Migrations | `Estoque.Api/Migrations` | Histórico de evolução do banco | — |
| Biblioteca | `Estoque.Validacao` | Valida o formato dos dados; não conhece ASP.NET nem EF Core | Só validação |

## 2. Entidades: Categoria 1:N Produto

```mermaid
erDiagram
    CATEGORIA ||--o{ PRODUTO : "possui"

    CATEGORIA {
        int Id PK
        string Nome UK
        string Descricao
    }
    PRODUTO {
        int Id PK
        string Nome
        decimal Preco
        int QuantidadeEstoque
        int CategoriaId FK
    }
```

- Uma `Categoria` possui vários `Produto`; cada `Produto` pertence a uma `Categoria` (`CategoriaId`).
- A chave estrangeira usa `DeleteBehavior.Restrict`: o banco impede apagar uma categoria que ainda tem produtos. O Service verifica antes e responde **400** com mensagem clara.
- `Categoria.Produtos` tem `[JsonIgnore]` (evita ciclo no JSON). O `ProdutoRespostaDto` devolve `categoriaNome`, preenchido pelo `Include(p => p.Categoria)` do repositório.
- O login **não** usa tabela: o usuário padrão vem de `UsuarioPadrao` no `appsettings.json`.

## 3. Fluxo: cadastrar um produto (com login)

```mermaid
sequenceDiagram
    actor U as Usuário
    participant A as Angular (Produtos)
    participant I as tokenInterceptor
    participant C as ProdutoController
    participant S as ProdutoServico
    participant V as ProdutoValidacaoServico
    participant L as ValidadorProduto (NuGet)
    participant R as ProdutoRepositorio
    participant D as EstoqueDbContext / SQLite

    U->>A: preenche o formulário e clica em Cadastrar
    A->>I: POST /api/produto
    I->>C: adiciona Authorization: Bearer token
    Note over C: [Authorize] confere o token (sem token = 401)
    C->>S: CadastrarAsync(dto)
    S->>V: Validar(dto)
    V->>L: ValidarNome, ValidarPreco, ValidarQuantidade
    L-->>V: true ou false
    V-->>S: lista de erros
    alt formato inválido
        S-->>C: (null, erros)
        C-->>A: 400 com a lista de mensagens
    else categoria não existe
        S-->>C: (null, ["Categoria informada não existe"])
        C-->>A: 400
    else dados válidos
        S->>R: AdicionarAsync + SalvarAsync
        R->>D: INSERT
        S-->>C: (ProdutoRespostaDto, [])
        C-->>A: 201 Created + Location
    end
    A-->>U: mostra a lista de erros ou "Produto cadastrado com sucesso"
```

## 4. Fluxo: login

```mermaid
sequenceDiagram
    participant A as Angular (Login)
    participant C as AuthController
    participant S as AutenticacaoServico
    participant J as JwtServico

    A->>C: POST /api/auth/login {login, senha}
    C->>S: ValidarCredenciais (compara com UsuarioPadrao do appsettings.json)
    alt credenciais inválidas
        C-->>A: 401 {mensagem}
    else
        C->>J: GerarToken(login) (HS256, expira em Jwt:ExpiracaoMinutos)
        C-->>A: 200 {token}
        A->>A: Auth guarda o token (localStorage + signal)
    end
    Note over A: authGuard só abre as telas com token válido.<br/>Se a API responder 401, o interceptor faz logout e volta para /login.
```

## 5. Inicialização da API

1. `Program.cs` registra serviços, repositórios, EF Core (SQLite), JWT, CORS e Swagger.
2. Ao iniciar: `Database.MigrateAsync()` aplica as migrations pendentes (`CriacaoInicial` e `AdicionarDescricaoCategoria`).
3. `EstoqueDbSeed.SemearAsync` insere categorias e produtos de exemplo **somente se ainda não existirem** (compara pelo nome), então pode rodar várias vezes sem duplicar.

## 6. Versionamento da biblioteca (SemVer)

| Versão | O que contém | Por que esse número |
|---|---|---|
| **1.0.0** | `ValidadorProduto` (nome, preço, quantidade) | primeira versão estável |
| **1.1.0** | + `ValidadorCategoria` (nome, descrição) | recurso **novo e compatível**: quem usa a 1.0.0 continua funcionando → sobe o **MINOR** |
| _1.1.1_ (exemplo) | correção de bug sem mudar a API pública | **PATCH** |
| _2.0.0_ (exemplo) | remover/renomear método, mudar assinatura ou endurecer uma regra | quebra compatibilidade → **MAJOR** |

A API usa `PackageReference` para `Estoque.Validacao` 1.1.0, restaurada do feed local `backend/FeedNuGetLocal` (configurado em `backend/nuget.config`, junto com o nuget.org para as demais dependências).
