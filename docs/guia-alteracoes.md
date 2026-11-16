# Guia de alterações para estudar

Passo a passo das alterações que podem ser pedidas. Cada cenário diz **em que pasta rodar**, **quais arquivos editar**, **o código** e **como conferir**.

**Convenções deste guia**

- `RAIZ` = pasta `SistemaEstoque/` (onde ficam `backend/`, `frontend/`, `docs/`).
- Comandos do back-end rodam em `RAIZ/backend`; os do front-end, em `RAIZ/frontend`.
- A API sobe em `http://localhost:5128`; o front, em `http://localhost:4200`. Login de demonstração: `admin` / `admin123`.
- Caminhos de arquivo são relativos a `backend/` (ex.: `Estoque.Api/Modelos/Produto.cs`) ou a `frontend/`.

**Antes de qualquer cenário:** a API só consegue restaurar a biblioteca se `backend/FeedNuGetLocal` tiver os `.nupkg`. Se estiver vazio, rode na RAIZ `./scripts/publicar-feed.sh` (Git Bash) ou `.\scripts\publicar-feed.ps1` (PowerShell).

**Onde cada coisa mora (para decidir rápido onde mexer)**

| Pedido | Camada | Arquivo típico |
|---|---|---|
| Formato do dado (tamanho, faixa) | biblioteca | `Estoque.Validacao/Validador*.cs` |
| Regra de negócio (existe? duplicado? limite?) | Service | `Estoque.Api/Servicos/*Servico.cs` |
| Status HTTP da resposta | Controller | `Estoque.Api/Controllers/*Controller.cs` |
| Coluna nova / índice / relacionamento | Modelo + DbContext + migration | `Estoque.Api/Modelos`, `Dados/EstoqueDbContext.cs` |
| Consulta ao banco | Repositório | `Estoque.Api/Repositorios/*Repositorio.cs` |
| Tela, formulário, tabela | Angular | `frontend/src/app/paginas/*` |

---

## Roteiro de estudo — caminho de um produto

Use este roteiro para entender como um cadastro atravessa o front-end, a API e o banco. Primeiro, leia os arquivos na ordem abaixo. Ao terminar cada um, tente explicar sua responsabilidade sem consultar o código.

### 1. Leitura guiada

| Ordem | Arquivo | O que observar |
|---|---|---|
| 1 | `backend/Estoque.Api/Program.cs` | Configuração da aplicação, registros de injeção de dependência, SQLite/EF Core, autenticação JWT, CORS e pipeline HTTP. Na inicialização, aplica migrations e executa o seed. |
| 2 | `backend/Estoque.Api/Controllers/ProdutoController.cs` | Endpoints de produto, chamada a `IProdutoServico`, tradução dos resultados em respostas HTTP e `[Authorize]` nas operações de escrita. |
| 3 | `backend/Estoque.Api/Servicos/ProdutoServico.cs` | Coordenação do cadastro, consulta, atualização e remoção. Aqui ficam regras de negócio, como verificar se a categoria existe, e a conversão entre DTO e entidade. |
| 4 | `backend/Estoque.Api/Servicos/ProdutoValidacaoServico.cs` | Adaptador da API: chama as regras da biblioteca e monta as mensagens de erro que o restante da API usa. |
| 5 | `backend/Estoque.Validacao/ValidadorProduto.cs` | Regras de formato independentes de ASP.NET Core e EF Core: nome entre 3 e 100 caracteres, preço maior que zero e até 1.000.000, quantidade de 0 a 1.000.000. |
| 6 | `backend/Estoque.Api/Dados/EstoqueDbContext.cs` | `DbSet`s das entidades e mapeamentos do banco, incluindo a relação Categoria–Produto e a restrição de exclusão. |

Para completar o percurso até o banco, leia também `backend/Estoque.Api/Repositorios/ProdutoRepositorio.cs`: é o repositório que usa o `EstoqueDbContext` para buscar, adicionar, remover e salvar produtos.

### 2. Reconstrução do caminho de uma requisição

Feche os arquivos e desenhe o fluxo de um **POST de cadastro**. Depois compare com o diagrama:

```mermaid
sequenceDiagram
    actor U as Usuário
    participant A as Angular
    participant PS as ProdutoServico (Angular)
    participant I as tokenInterceptor
    participant C as ProdutoController
    participant S as ProdutoServico (API)
    participant V as ProdutoValidacaoServico
    participant L as ValidadorProduto (biblioteca)
    participant CR as CategoriaRepositorio
    participant R as ProdutoRepositorio
    participant D as EstoqueDbContext / SQLite

    U->>A: Preenche e envia o formulário
    A->>PS: cadastrar(produto)
    PS->>I: POST via HttpClient
    I->>C: Envia a requisição; inclui Bearer token se houver
    Note over C: POST exige JWT; sem token a API responde 401 antes de executar a ação
    C->>S: CadastrarAsync(dto)
    S->>V: Validar(dto)
    V->>L: ValidarNome, ValidarPreco, ValidarQuantidade
    L-->>V: Resultado de cada regra
    V-->>S: Lista de erros
    alt Dados fora do formato esperado
        S-->>C: Retorna os erros de validação
        C-->>A: 400 Bad Request
    else Dados válidos
        S->>CR: Busca a categoria informada
        alt Categoria inexistente
            CR-->>S: Não encontrada
            S-->>C: Erro de regra de negócio
            C-->>A: 400 Bad Request
        else Categoria existente
            S->>R: Adiciona o produto e salva
            R->>D: EF Core grava no SQLite
            D-->>R: Confirma a gravação
            R-->>S: Operação concluída
            S-->>C: ProdutoRespostaDto
            C-->>A: 201 Created
        end
    end
```

O interceptor só acrescenta o token quando existe um e a URL é da API. A API protege o `POST`, `PUT` e `DELETE`; as consultas `GET` de produtos são públicas. Em `PUT`, o fluxo de validação e verificação da categoria também acontece; em `GET`, a biblioteca de validação não é chamada.

### 3. Conceitos para explicar em voz alta

**Injeção de dependência:** uma classe recebe os objetos de que precisa, em vez de criá-los diretamente. Por exemplo, `ProdutoController` recebe `IProdutoServico` no construtor; em `Program.cs`, a API registra `IProdutoServico` para usar `ProdutoServico`.

**Por que `AddScoped`:** cria uma instância por escopo da requisição. Assim, serviços e repositórios podem usar o contexto de banco daquela requisição, sem compartilhar uma instância entre requisições. O contexto é descartado ao fim do escopo. `AddDbContext<EstoqueDbContext>` também registra o contexto com esse ciclo de vida por padrão.

**Validação versus regra de negócio:**

| Tipo | Pergunta respondida | Exemplo neste projeto |
|---|---|---|
| Validação (biblioteca) | Os valores enviados têm formato e limites aceitáveis? | Nome muito curto ou preço negativo. |
| Regra de negócio (Service) | A operação é permitida considerando o estado do sistema? | A categoria informada precisa existir. |

As duas situações podem resultar em `400 Bad Request`, mas têm causas diferentes: a primeira é tratada pelo `ProdutoValidacaoServico` e pela biblioteca; a segunda, pelo `ProdutoServico`, que consulta as categorias.

**Por que o Controller não contém regras de negócio:** sua função é receber a requisição, chamar o Service e traduzir o resultado para HTTP. A lógica de negócio fica no Service, e as regras de formato ficam na biblioteca. Essa separação mantém as responsabilidades claras e facilita testar cada camada. Escolher `400`, `404` ou `201` é responsabilidade HTTP do Controller, não uma regra de negócio.

### 4. Exercício de revisão

Sem olhar as respostas, explique:

1. Em qual arquivo a API registra qual implementação deve atender `IProdutoServico`?
2. Qual classe da API chama `ValidadorProduto`?
3. Qual é a diferença entre preço negativo e categoria inexistente?
4. O que o Controller faz quando o Service devolve erros?
5. Qual camada usa o `EstoqueDbContext` para acessar os produtos?

<details>
<summary>Conferir respostas</summary>

1. `Program.cs`, com o registro `AddScoped<IProdutoServico, ProdutoServico>()`.
2. `ProdutoValidacaoServico`.
3. Preço negativo é falha de validação dos dados; categoria inexistente é uma regra de negócio não atendida. No cadastro, ambas resultam em `400`, mas são detectadas em camadas diferentes.
4. Traduz os erros em uma resposta `400 Bad Request`.
5. `ProdutoRepositorio`.

</details>

---

## Cenário 1 — Adicionar uma propriedade a `Produto`

**Pedido de exemplo:** "Cada produto deve ter uma unidade de medida (`un`, `kg`, `cx`...), de até 10 caracteres, obrigatória, com valor padrão `un`."

**Arquivos a editar**

| # | Arquivo | Alteração |
|---|---|---|
| 1 | `Estoque.Api/Modelos/Produto.cs` | nova propriedade (entidade) |
| 2 | `Estoque.Api/Modelos/Dtos/ProdutoEntradaDto.cs` | nova propriedade (o que o cliente envia) |
| 3 | `Estoque.Api/Modelos/Dtos/ProdutoRespostaDto.cs` | propriedade + preenchimento em `DeProduto` |
| 4 | `Estoque.Validacao/ValidadorProduto.cs` e `Estoque.Validacao.Testes/ValidadorProdutoTestes.cs` | regra de validação + teste |
| 5 | `Estoque.Api/Servicos/ProdutoValidacaoServico.cs` | chama a regra nova e define a mensagem |
| 6 | `Estoque.Api/Servicos/ProdutoServico.cs` | copia o campo em `CadastrarAsync` e `AtualizarAsync` |
| 7 | migration (comandos abaixo) | cria a coluna no SQLite |
| 8 | `frontend/src/app/modelos/produto.ts` | interfaces Angular (Cenário 3 faz a tela) |

**Passo 1 — entidade e DTOs**

```csharp
// Estoque.Api/Modelos/Produto.cs  (dentro da classe, junto de QuantidadeEstoque)
public string UnidadeMedida { get; set; } = "un";
```

```csharp
// Estoque.Api/Modelos/Dtos/ProdutoEntradaDto.cs
public string UnidadeMedida { get; set; } = "un";
```

```csharp
// Estoque.Api/Modelos/Dtos/ProdutoRespostaDto.cs
public string UnidadeMedida { get; set; } = string.Empty;
// ...e dentro de DeProduto, no new ProdutoRespostaDto { ... }:
UnidadeMedida = produto.UnidadeMedida,
```

**Passo 2 — regra de validação na biblioteca**

```csharp
// Estoque.Validacao/ValidadorProduto.cs
/// <summary>Unidade de medida obrigatória, de 1 a 10 caracteres.</summary>
public static bool ValidarUnidadeMedida(string? unidadeMedida)
{
    if (string.IsNullOrWhiteSpace(unidadeMedida))
        return false;

    return unidadeMedida.Trim().Length <= 10;
}
```

```csharp
// Estoque.Validacao.Testes/ValidadorProdutoTestes.cs
[Theory]
[InlineData("un", true)]
[InlineData("kg", true)]
[InlineData("caixa grande", false)]   // 12 caracteres
[InlineData("", false)]
[InlineData(null, false)]
public void ValidarUnidadeMedida_DeveRetornarEsperado(string? unidade, bool esperado)
{
    // Arrange

    // Act
    var resultado = ValidadorProduto.ValidarUnidadeMedida(unidade);

    // Assert
    Assert.Equal(esperado, resultado);
}
```

```csharp
// Estoque.Api/Servicos/ProdutoValidacaoServico.cs  (dentro de Validar)
if (!ValidadorProduto.ValidarUnidadeMedida(produto.UnidadeMedida))
    erros.Add("Unidade de medida inválida, informe de 1 a 10 caracteres");
```

Como a regra está na **biblioteca**, a API só enxerga `ValidarUnidadeMedida` depois que existir um pacote novo: faça agora o **Cenário 2, passos 3 a 5** (versão 1.2.0, `pack` e atualização da referência) e volte aqui.

**Passo 3 — Service**

```csharp
// Estoque.Api/Servicos/ProdutoServico.cs
// em CadastrarAsync, no new Produto { ... }:
UnidadeMedida = dto.UnidadeMedida.Trim(),

// em AtualizarAsync, junto das outras atribuições a "existente":
existente.UnidadeMedida = dto.UnidadeMedida.Trim();
```

**Passo 4 — migration e banco** (rodar em `RAIZ/backend`)

```bash
cd backend
dotnet ef migrations add AdicionarUnidadeMedida --project Estoque.Api --startup-project Estoque.Api --output-dir Migrations
```

Abra o arquivo gerado `Estoque.Api/Migrations/<data>_AdicionarUnidadeMedida.cs`. Como a coluna é obrigatória, o EF gera `defaultValue: ""`. Troque para o padrão desejado, para que os produtos já existentes fiquem com `un`:

```csharp
migrationBuilder.AddColumn<string>(
    name: "UnidadeMedida",
    table: "Produtos",
    type: "TEXT",
    nullable: false,
    defaultValue: "un");      // era ""
```

Aplique no banco:

```bash
dotnet ef database update --project Estoque.Api --startup-project Estoque.Api
```

(A API também aplica migrations pendentes ao iniciar, mas aplicar antes mostra erros de migration na hora.)

**Passo 5 — interfaces Angular** (`frontend/src/app/modelos/produto.ts`)

```ts
export interface Produto {
  // ...campos existentes
  unidadeMedida: string;
}

export interface ProdutoEntrada {
  // ...campos existentes
  unidadeMedida: string;
}
```

**Como conferir**

```bash
cd backend/Estoque.Api
dotnet run
```

Em outro terminal (PowerShell): `Invoke-RestMethod http://localhost:5128/api/produto | Format-Table nome, unidadeMedida`.
Todos os produtos devem mostrar `un`. Um `POST` com `"unidadeMedida": "caixa grande"` deve dar **400** com a mensagem nova (veja o Cenário 5 para obter o token).

---

## Cenário 2 — Adicionar uma regra de validação (biblioteca, testes e SemVer)

**Pedido de exemplo:** "O preço não pode ter mais de 2 casas decimais. Crie a regra, os testes, gere a versão 1.2.0 do pacote e faça a API usá-la."

**Arquivos a editar:** `Estoque.Validacao/ValidadorProduto.cs` · `Estoque.Validacao.Testes/ValidadorProdutoTestes.cs` · `Estoque.Validacao/Estoque.Validacao.csproj` · `Estoque.Api/Estoque.Api.csproj` · `Estoque.Api/Servicos/ProdutoValidacaoServico.cs`

**Passo 1 — regra na biblioteca**

```csharp
// Estoque.Validacao/ValidadorProduto.cs
/// <summary>Preço com no máximo 2 casas decimais.</summary>
public static bool ValidarCasasDecimaisPreco(decimal preco)
{
    return decimal.Round(preco, 2) == preco;
}
```

**Passo 2 — testes (padrão Arrange-Act-Assert) e `dotnet test`**

`decimal` não pode ser usado em `[InlineData]`; use `double` e converta.

```csharp
// Estoque.Validacao.Testes/ValidadorProdutoTestes.cs
[Theory]
[InlineData(10, true)]
[InlineData(10.5, true)]
[InlineData(10.55, true)]
[InlineData(10.555, false)]
[InlineData(0.001, false)]
public void ValidarCasasDecimaisPreco_DeveRetornarEsperado(double preco, bool esperado)
{
    // Arrange
    var valor = (decimal)preco;

    // Act
    var resultado = ValidadorProduto.ValidarCasasDecimaisPreco(valor);

    // Assert
    Assert.Equal(esperado, resultado);
}
```

```bash
cd backend
dotnet test Estoque.Validacao.Testes/Estoque.Validacao.Testes.csproj
```

Deve terminar com `Aprovado!` / `Passed!` e nenhum teste com falha.

**Passo 3 — escolher a versão (SemVer)**

| Mudança | Exemplo | Sobe |
|---|---|---|
| Correção sem mudar o que a biblioteca promete | bug no limite do nome | PATCH: 1.1.0 → 1.1.1 |
| Método novo, nada quebra | `ValidarCasasDecimaisPreco` | **MINOR: 1.1.0 → 1.2.0** |
| Remover/renomear método, mudar assinatura ou **endurecer uma regra** existente | nome mínimo de 3 para 5 | MAJOR: 1.x → 2.0.0 |

Aqui é um método novo e compatível, então **1.2.0**. Edite `Estoque.Validacao/Estoque.Validacao.csproj`:

```xml
<Version>1.2.0</Version>
```

**Passo 4 — gerar o pacote no feed local**

```bash
cd backend
dotnet pack Estoque.Validacao/Estoque.Validacao.csproj -c Release -p:PackageVersion=1.2.0 -o FeedNuGetLocal
```

Confira: `ls FeedNuGetLocal` deve listar `Estoque.Validacao.1.0.0.nupkg`, `1.1.0` e `1.2.0`.

**Passo 5 — atualizar a referência da API e restaurar**

```xml
<!-- Estoque.Api/Estoque.Api.csproj -->
<PackageReference Include="Estoque.Validacao" Version="1.2.0" />
```

```bash
cd backend
dotnet restore Estoque.Api/Estoque.Api.csproj
```

Se o restore reclamar que não achou `1.2.0` ou usar um conteúdo antigo (você regerou o mesmo número), apague a pasta do cache e restaure de novo:
`rm -rf ~/.nuget/packages/estoque.validacao` (Git Bash) ou `Remove-Item -Recurse -Force "$env:USERPROFILE\.nuget\packages\estoque.validacao"` (PowerShell).

**Passo 6 — usar a regra na API**

```csharp
// Estoque.Api/Servicos/ProdutoValidacaoServico.cs  (dentro de Validar)
if (!ValidadorProduto.ValidarCasasDecimaisPreco(produto.Preco))
    erros.Add("Preço inválido, use no máximo 2 casas decimais");
```

**Como confirmar que a API usa a versão atualizada**

```bash
cd backend
dotnet list Estoque.Api/Estoque.Api.csproj package
```

A linha `Estoque.Validacao` deve mostrar `Requested 1.2.0` e `Resolved 1.2.0`. Para ver na prática: `dotnet build Estoque.Api/Estoque.Api.csproj` compila (o método novo existe), e um `POST /api/produto` com `"preco": 10.555` responde **400** com a mensagem do passo 6.

---

## Cenário 3 — Adicionar um campo ao formulário Angular

**Pedido de exemplo:** "Mostre e permita editar a unidade de medida do produto na tela de produtos." (continua o Cenário 1; a API já devolve e aceita `unidadeMedida`)

**Arquivos a editar** (em `frontend/src/app/`)

| Arquivo | Para quê |
|---|---|
| `modelos/produto.ts` | interfaces `Produto` e `ProdutoEntrada` com `unidadeMedida: string` (Cenário 1, passo 5) |
| `paginas/produtos/produtos.ts` | estado do campo (`signal`), envio em `salvar()`, preenchimento em `editar()`, limpeza em `cancelar()` |
| `paginas/produtos/produtos.html` | `<input>` no formulário e coluna/valor na tabela |
| `servicos/produto-servico.ts` | **não precisa mudar**: `cadastrar` e `atualizar` já enviam o objeto `ProdutoEntrada` inteiro pelo `HttpClient` |

**`produtos.ts`**

```ts
// junto dos outros signals
protected readonly unidadeMedida = signal('un');

// em salvar(): dentro de const dados: ProdutoEntrada = { ... }
unidadeMedida: this.unidadeMedida(),

// em editar(produto): junto dos outros .set(...)
this.unidadeMedida.set(produto.unidadeMedida);

// em cancelar(): junto dos outros .set(...)
this.unidadeMedida.set('un');
```

**`produtos.html`**

```html
<!-- no formulário, junto de "Quantidade em estoque" -->
<label>
  Unidade de medida
  <input type="text" name="unidadeMedida" [(ngModel)]="unidadeMedida" />
</label>

<!-- na tabela: troque a célula do estoque -->
<td class="numero">{{ produto.quantidadeEstoque }} {{ produto.unidadeMedida }}</td>
```

**Compilar e iniciar** (em `RAIZ/frontend`)

```bash
cd frontend
npm install
npx ng serve      # http://localhost:4200
npx ng build      # build de produção: deve terminar sem erros
```

**Como conferir:** abra http://localhost:4200, faça login (`admin` / `admin123`), vá em Produtos. A coluna de estoque mostra `30 un`. Edite um produto trocando a unidade para `kg` e salve: a lista recarrega com `kg`. Digite uma unidade com mais de 10 caracteres: a lista vermelha mostra a mensagem 400 da API.

---

## Cenário 4 — Criar um endpoint de relatório

**Pedido de exemplo:** "Crie `GET /api/relatorio/sem-estoque`, que lista os produtos com quantidade zero."

**Fluxo:** `RelatorioController` → `RelatorioServico` → `ProdutoRepositorio` → `EstoqueDbContext` → SQLite. O Controller só chama o Service; a consulta fica no Repositório.

**1. Repositório**

```csharp
// Estoque.Api/Interfaces/IProdutoRepositorio.cs
Task<List<Produto>> ListarSemEstoqueAsync();
```

```csharp
// Estoque.Api/Repositorios/ProdutoRepositorio.cs
public async Task<List<Produto>> ListarSemEstoqueAsync()
{
    return await _contexto.Produtos
        .Include(p => p.Categoria)
        .Where(p => p.QuantidadeEstoque == 0)
        .OrderBy(p => p.Nome)
        .ToListAsync();
}
```

**2. Service**

```csharp
// Estoque.Api/Interfaces/IRelatorioServico.cs
Task<List<ProdutoRespostaDto>> ListarSemEstoqueAsync();
```

```csharp
// Estoque.Api/Servicos/RelatorioServico.cs
public async Task<List<ProdutoRespostaDto>> ListarSemEstoqueAsync()
{
    var produtos = await _produtoRepositorio.ListarSemEstoqueAsync();
    return produtos.Select(ProdutoRespostaDto.DeProduto).ToList();
}
```

**3. Controller**

```csharp
// Estoque.Api/Controllers/RelatorioController.cs
[HttpGet("sem-estoque")]
public async Task<ActionResult<List<ProdutoRespostaDto>>> SemEstoque()
{
    return Ok(await _relatorioServico.ListarSemEstoqueAsync());
}
```

**Rota de exemplo:** `GET http://localhost:5128/api/relatorio/sem-estoque` (consulta pública, sem token).

**Chamar com `curl` (Git Bash)**

```bash
curl -s http://localhost:5128/api/relatorio/sem-estoque
```

**Chamar com PowerShell**

```powershell
Invoke-RestMethod -Uri "http://localhost:5128/api/relatorio/sem-estoque" | Format-Table id, nome, quantidadeEstoque, categoriaNome
```

**Como conferir:** com o seed nenhum produto está zerado, então a resposta inicial é `[]`. Zere um produto (use o `PUT` do Cenário 5 com `quantidadeEstoque = 0`) e repita a chamada: o produto aparece.

---

## Cenário 5 — Testar login e chamar um endpoint protegido (PowerShell)

Credenciais de demonstração (README): `admin` / `admin123`. A API precisa estar rodando (`cd backend/Estoque.Api; dotnet run`).

```powershell
# Variáveis
$url = "http://localhost:5128/api"
$produtoJson = '{ "nome": "Webcam Full HD", "preco": 199.9, "quantidadeEstoque": 10, "categoriaId": 1 }'

# 1) Sem token => 401 (escrita é protegida)
try {
    Invoke-RestMethod -Method Post -Uri "$url/produto" -ContentType "application/json" -Body $produtoJson
} catch {
    "Status sem token: " + $_.Exception.Response.StatusCode.value__     # 401
}

# 2) Login => devolve o token
$corpoLogin = @{ login = "admin"; senha = "admin123" } | ConvertTo-Json
$resposta = Invoke-RestMethod -Method Post -Uri "$url/auth/login" -ContentType "application/json" -Body $corpoLogin
$token = $resposta.token
"Token: " + $token.Substring(0, 25) + "..."

# 3) Com token => 201 e o produto criado
$cabecalho = @{ Authorization = "Bearer $token" }
$criado = Invoke-RestMethod -Method Post -Uri "$url/produto" -Headers $cabecalho -ContentType "application/json" -Body $produtoJson
$criado

# 4) Atualizar (200) e excluir (204) o produto criado
$corpoPut = '{ "nome": "Webcam Full HD", "preco": 189.9, "quantidadeEstoque": 0, "categoriaId": 1 }'
Invoke-RestMethod -Method Put -Uri "$url/produto/$($criado.id)" -Headers $cabecalho -ContentType "application/json" -Body $corpoPut
Invoke-RestMethod -Method Delete -Uri "$url/produto/$($criado.id)" -Headers $cabecalho

# 5) Login errado => 401
try {
    Invoke-RestMethod -Method Post -Uri "$url/auth/login" -ContentType "application/json" -Body (@{ login = "admin"; senha = "errada" } | ConvertTo-Json)
} catch {
    "Status login errado: " + $_.Exception.Response.StatusCode.value__  # 401
}
```

**O que observar**

| Chamada | Resultado esperado |
|---|---|
| `POST /api/produto` sem token | `401` (o `catch` imprime o status) |
| `POST /api/auth/login` correto | objeto com `token` |
| `POST /api/produto` com `Authorization: Bearer ...` | `201` e o produto com `id` e `categoriaNome` |
| `GET /api/produto` sem token | `200` (consulta pública) |

O token expira em 60 minutos (`Jwt:ExpiracaoMinutos`); depois disso a escrita volta a dar `401` e é preciso fazer login de novo.

Equivalente em Git Bash:

```bash
URL=http://localhost:5128/api
curl -s -o /dev/null -w "sem token: %{http_code}\n" -X POST $URL/produto -H "Content-Type: application/json" -d '{"nome":"Webcam Full HD","preco":199.9,"quantidadeEstoque":10,"categoriaId":1}'
TOKEN=$(curl -s -X POST $URL/auth/login -H "Content-Type: application/json" -d '{"login":"admin","senha":"admin123"}' | sed -E 's/.*"token":"([^"]+)".*/\1/')
curl -s -w "\ncom token: %{http_code}\n" -X POST $URL/produto -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d '{"nome":"Webcam Full HD","preco":199.9,"quantidadeEstoque":10,"categoriaId":1}'
```

---

## Cenário 6 — Restaurar, testar e iniciar o projeto

Use **dois terminais**. Todos os comandos partem da RAIZ (`SistemaEstoque/`).

**Terminal 1 — back-end** (diretório `backend`, depois `backend/Estoque.Api`)

```bash
cd backend
dotnet restore SistemaEstoque.sln                                            # restaura pacotes (usa o feed local + nuget.org)
dotnet build SistemaEstoque.sln                                              # compila biblioteca, testes e API
dotnet test Estoque.Validacao.Testes/Estoque.Validacao.Testes.csproj         # testes da biblioteca de validação

cd Estoque.Api
dotnet ef database update          # opcional: aplica as migrations (a API também faz isso ao iniciar)
dotnet run                         # API em http://localhost:5128 | Swagger em http://localhost:5128/swagger
```

**Terminal 2 — front-end** (diretório `frontend`)

```bash
cd frontend
npm install                        # restaura as dependências do Angular
npx ng build                       # build de produção (confere se compila)
npx ng serve                       # http://localhost:4200
```

Abra http://localhost:4200 e entre com `admin` / `admin123`.

**Se algo falhar**

| Sintoma | Causa provável | Solução |
|---|---|---|
| `NU1101: Unable to find package Estoque.Validacao` | `backend/FeedNuGetLocal` sem os `.nupkg` | RAIZ: `./scripts/publicar-feed.sh` (ou `.ps1`), depois `dotnet restore` |
| Restore usa pacote antigo do mesmo número | cache global do NuGet | apague `~/.nuget/packages/estoque.validacao` (Windows: `%USERPROFILE%\.nuget\packages\estoque.validacao`) |
| `dotnet nuget locals all --clear` falha com "arquivo em uso" | outra ferramenta usa o cache | não use esse comando; apague só a pasta acima |
| `no such table` ou erro de migration | banco antigo de outra versão do projeto | apague `backend/Estoque.Api/estoque.db` (e `-shm`/`-wal`) e rode `dotnet run` |
| `The model for context 'EstoqueDbContext' has pending changes` | o modelo mudou e não existe migration | `dotnet ef migrations add NomeDaMudanca --project Estoque.Api --startup-project Estoque.Api --output-dir Migrations` (rodando em `backend`). Plano B: `./scripts/recriar-migrations.sh` |
| `dotnet ef` não encontrado | ferramenta não instalada | `dotnet tool install --global dotnet-ef` |
| `npm: command not found` | Node.js não instalado (ou terminal aberto antes da instalação) | instale o Node LTS e abra um terminal novo |
| Navegador: *blocked by CORS policy* | origem do front diferente de `http://localhost:4200` | veja o Cenário 9 |
| Front: "Não foi possível conectar à API" | API parada ou porta diferente | `dotnet run` em `backend/Estoque.Api` e confira `frontend/src/app/config.ts` |
| `database is locked` | duas instâncias da API no mesmo `.db` | feche a outra instância |

---

## Cenário 7 — Alterar uma regra de negócio (Service)

**Pedido de exemplo:** "Cada categoria aceita no máximo 20 produtos. Acima disso, a API responde 400 com *Categoria atingiu o limite de 20 produtos*."

**Arquivo:** `Estoque.Api/Servicos/ProdutoServico.cs` (regra de negócio → Service; o Controller não muda)

```csharp
// campo da classe
private const int LimiteProdutosPorCategoria = 20;

// em CadastrarAsync, logo depois do "if (categoria is null) { ... }"
var produtosDaCategoria = await _repositorio.ListarAsync(categoria.Id);

if (produtosDaCategoria.Count >= LimiteProdutosPorCategoria)
{
    erros.Add($"Categoria atingiu o limite de {LimiteProdutosPorCategoria} produtos");
    return (null, erros);
}
```

**Como conferir:** troque temporariamente o limite para `3` (a categoria Periféricos do seed já tem 3 produtos) e faça `POST /api/produto` com `"categoriaId": 1` (token, Cenário 5): resposta **400** com a mensagem. Volte para 20.

**Pegadinha:** colocar o `if` antes de verificar `categoria is null` gera `NullReferenceException` (500).

---

## Cenário 8 — Mudar um status HTTP

**Pedido de exemplo A:** "Excluir categoria com produtos deve responder **409 Conflict**."

```csharp
// Estoque.Api/Controllers/CategoriaController.cs  (no switch de Remover)
ResultadoRemocao.PossuiProdutos => Conflict(new List<string> { "Categoria possui produtos vinculados e não pode ser excluída" }),
```

**Pedido de exemplo B:** "O `PUT` de produto deve responder **204 No Content**, sem corpo."

```csharp
// Estoque.Api/Controllers/ProdutoController.cs
[HttpPut("{id}")]
[Authorize]
public async Task<IActionResult> Atualizar(int id, ProdutoEntradaDto produto)   // era Task<ActionResult<ProdutoRespostaDto>>
{
    var (_, encontrado, erros) = await _produtoServico.AtualizarAsync(id, produto);

    if (erros.Count > 0)
        return BadRequest(erros);

    if (!encontrado)
        return NotFound(new List<string> { "Produto não encontrado" });

    return NoContent();      // era Ok(atualizado)
}
```

No Angular, em `frontend/src/app/servicos/produto-servico.ts`, o método `atualizar` passa a retornar `Observable<void>` (`this.http.put<void>(...)`). O `produtos.ts` não muda (usa `.pipe(map(() => ...))`).

**Como conferir:** o `Estoque.http` e o PowerShell do Cenário 5 mostram o código recebido (`DELETE` de categoria com produtos: 409; `PUT`: 204).

---

## Cenário 9 — JWT, credenciais e CORS

| Pedido | Onde | Alteração |
|---|---|---|
| Token expira em 15 minutos | `Estoque.Api/appsettings.json` | `"ExpiracaoMinutos": 15` |
| Trocar usuário e senha de demonstração | `Estoque.Api/appsettings.json` | `"UsuarioPadrao": { "Login": "gerente", "Senha": "estoque2026" }` (e atualizar o README) |
| Mudar o limite de "estoque baixo" do relatório | `Estoque.Api/appsettings.json` | `"Estoque": { "LimiteEstoqueBaixo": 10 }` |
| Liberar outra origem (front em outra porta) | `Estoque.Api/Program.cs` | `politica.WithOrigins("http://localhost:4200", "http://localhost:4300")` |
| Colocar o nome do usuário em outra claim | `Estoque.Api/Servicos/JwtServico.cs` | `new Claim(ClaimTypes.Name, usuario)` no array `claims` |

Depois de editar, **reinicie a API** (`dotnet run`). Para o CORS com porta nova: `npx ng serve --port 4300` no front.

**Como conferir:** faça login de novo (Cenário 5). Para testar a expiração use `"ExpiracaoMinutos": 1` e repita a escrita depois de 1 minuto: `401`. Sem o ajuste do CORS, o navegador mostra *blocked by CORS policy*.

**Pegadinha:** a barra final quebra a origem (`"http://localhost:4300/"` não casa).

---

## Cenário 10 — Alterar a carga inicial (seed)

**Arquivo:** `Estoque.Api/Dados/EstoqueDbSeed.cs`

O seed é **idempotente**: só insere categorias e produtos cujo **nome ainda não existe**.

- **Adicionar** um produto ou categoria novo: inclua a linha no array e reinicie a API; ele é inserido sem apagar nada.

  ```csharp
  ("Detergente neutro 500ml", 3.20m, 40, "Limpeza"),   // dentro do array "produtos"
  ```

  (se a categoria for nova, acrescente-a também no array `categorias`).

- **Alterar** preço, quantidade ou nome de um registro que já existe **não tem efeito** (o nome já existe). Para ver a mudança, apague o banco e suba a API de novo:

  ```bash
  cd backend/Estoque.Api
  rm -f estoque.db estoque.db-shm estoque.db-wal     # PowerShell: Remove-Item estoque.db*
  dotnet run
  ```

**Como conferir:** `Invoke-RestMethod http://localhost:5128/api/produto` mostra os dados novos; reiniciar a API duas vezes seguidas não duplica nada.

---

## Cenário 11 — Índice único no banco (migration sem coluna nova)

**Pedido de exemplo:** "Dois produtos não podem ter o mesmo nome (sem diferenciar maiúsculas). Garanta no banco e no Service, respondendo 400 com mensagem clara."

**1. Banco — `Estoque.Api/Dados/EstoqueDbContext.cs`**, em `OnModelCreating`:

```csharp
modelBuilder.Entity<Produto>()
    .HasIndex(p => p.Nome)
    .IsUnique();
```

**2. Repositório**

```csharp
// Estoque.Api/Interfaces/IProdutoRepositorio.cs
Task<Produto?> BuscarPorNomeAsync(string nome);
```

```csharp
// Estoque.Api/Repositorios/ProdutoRepositorio.cs
public async Task<Produto?> BuscarPorNomeAsync(string nome)
{
    var nomeMinusculo = nome.ToLower();
    return await _contexto.Produtos.FirstOrDefaultAsync(p => p.Nome.ToLower() == nomeMinusculo);
}
```

**3. Service — `Estoque.Api/Servicos/ProdutoServico.cs`**

```csharp
// em CadastrarAsync, depois da checagem da categoria:
var nome = dto.Nome.Trim();

if (await _repositorio.BuscarPorNomeAsync(nome) is not null)
{
    erros.Add($"Já existe um produto com o nome {nome}");
    return (null, erros);
}
// e use "Nome = nome" no new Produto { ... }

// em AtualizarAsync, depois da checagem da categoria:
var nome = dto.Nome.Trim();
var outroComMesmoNome = await _repositorio.BuscarPorNomeAsync(nome);

if (outroComMesmoNome is not null && outroComMesmoNome.Id != id)
{
    erros.Add($"Já existe um produto com o nome {nome}");
    return (null, true, erros);
}
// e use "existente.Nome = nome;"
```

**4. Migration** (em `RAIZ/backend`)

```bash
dotnet ef migrations add NomeProdutoUnico --project Estoque.Api --startup-project Estoque.Api --output-dir Migrations
dotnet ef database update --project Estoque.Api --startup-project Estoque.Api
```

A migration gerada deve conter `CreateIndex(name: "IX_Produtos_Nome", table: "Produtos", column: "Nome", unique: true)`.

**Como conferir:** `POST /api/produto` com o nome `mouse sem fio` (minúsculas) → **400** `Já existe um produto com o nome mouse sem fio`. Sem a checagem do Service, a violação do índice viraria **500**: o índice é a segunda barreira, o Service é a primeira.

---

## Checklist depois de qualquer alteração

- [ ] `cd backend && dotnet build SistemaEstoque.sln` sem erros
- [ ] `dotnet test Estoque.Validacao.Testes/Estoque.Validacao.Testes.csproj` verde
- [ ] Mudou o modelo do banco? Existe migration nova e ela foi aplicada
- [ ] Mudou a biblioteca? Versão nova no `.csproj`, `.nupkg` no `FeedNuGetLocal` e `Version` atualizada em `Estoque.Api.csproj`
- [ ] Testei: caso feliz, dado inválido (400), id inexistente (404), escrita sem token (401)
- [ ] `cd frontend && npx ng build` sem erros e a tela mostra a mudança e os erros da API
- [ ] Sei dizer **em qual arquivo e método** cada mudança foi feita
