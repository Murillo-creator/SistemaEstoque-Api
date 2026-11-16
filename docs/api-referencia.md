# Referência da API

Base: `http://localhost:5128` · JSON em camelCase · Swagger: `http://localhost:5128/swagger` (ambiente Development)

## Autenticação

- **Consultas (GET) são públicas.**
- **Escrita (POST, PUT, DELETE) exige o cabeçalho** `Authorization: Bearer <token>`. Sem token, com token inválido ou vencido: `401`.
- O token vem de `POST /api/auth/login` e expira em `Jwt:ExpiracaoMinutos` (60).

### POST `/api/auth/login`

```json
{ "login": "admin", "senha": "admin123" }
```

| Status | Corpo |
|---|---|
| 200 | `{ "token": "eyJhbGciOi..." }` |
| 401 | `{ "mensagem": "Usuário ou senha inválido" }` |

O usuário vem de `UsuarioPadrao` em `appsettings.json` (não há tabela de usuários).

## Categorias — `/api/categoria`

```json
{ "id": 1, "nome": "Periféricos", "descricao": "Mouses, teclados e headsets" }
```

| Método e rota | Token | O que faz | Status |
|---|---|---|---|
| `GET /api/categoria` | não | Lista as categorias por nome | 200 |
| `GET /api/categoria/{id}` | não | Busca uma categoria | 200 · 404 |
| `POST /api/categoria` | **sim** | Cadastra | 201 + `Location` · 400 · 401 |
| `PUT /api/categoria/{id}` | **sim** | Atualiza e devolve a categoria atualizada | 200 · 400 · 401 · 404 |
| `DELETE /api/categoria/{id}` | **sim** | Exclui | 204 · 400 · 401 · 404 |

Corpo do POST/PUT: `{ "nome": "Cabos", "descricao": "Cabos e adaptadores" }` (`descricao` opcional; o `id` enviado é ignorado).

| Validação (biblioteca → 400) | Mensagem |
|---|---|
| `nome` obrigatório, 3 a 50 caracteres | Nome da categoria inválido, informe de 3 a 50 caracteres |
| `descricao` opcional, até 200 caracteres | Descrição inválida, informe no máximo 200 caracteres |

| Regra de negócio (Service → 400) | Mensagem |
|---|---|
| Nome repetido (sem diferenciar maiúsculas) | Já existe uma categoria com o nome X |
| Excluir categoria que possui produtos | Categoria possui produtos vinculados e não pode ser excluída |

## Produtos — `/api/produto`

Resposta (`ProdutoRespostaDto`, já com o nome da categoria):

```json
{ "id": 3, "nome": "Headset gamer", "preco": 189.90, "quantidadeEstoque": 3, "categoriaId": 1, "categoriaNome": "Periféricos" }
```

| Método e rota | Token | O que faz | Status |
|---|---|---|---|
| `GET /api/produto` | não | Lista os produtos por nome | 200 |
| `GET /api/produto?categoriaId=1` | não | Lista só os produtos da categoria | 200 |
| `GET /api/produto/{id}` | não | Busca um produto | 200 · 404 |
| `POST /api/produto` | **sim** | Cadastra | 201 + `Location` · 400 · 401 |
| `PUT /api/produto/{id}` | **sim** | Atualiza e devolve o produto atualizado | 200 · 400 · 401 · 404 |
| `DELETE /api/produto/{id}` | **sim** | Exclui | 204 · 401 · 404 |

Corpo do POST/PUT (`ProdutoEntradaDto`):

```json
{ "nome": "Webcam Full HD", "preco": 199.9, "quantidadeEstoque": 10, "categoriaId": 1 }
```

| Validação (biblioteca → 400) | Mensagem |
|---|---|
| `nome` obrigatório, 3 a 100 caracteres | Nome do produto inválido, informe de 3 a 100 caracteres |
| `preco` maior que 0 e até 1.000.000 | Preço inválido, informe um valor maior que zero e até 1.000.000 |
| `quantidadeEstoque` de 0 a 1.000.000 | Quantidade em estoque inválida, informe um valor entre 0 e 1.000.000 |

| Regra de negócio (Service → 400) | Mensagem |
|---|---|
| `categoriaId` inexistente | Categoria informada não existe |

As mensagens inválidas chegam juntas, em uma lista:

```json
["Nome do produto inválido, informe de 3 a 100 caracteres", "Preço inválido, informe um valor maior que zero e até 1.000.000"]
```

## Relatório — `GET /api/relatorio/estoque` (público)

```json
{
  "totalProdutos": 8,
  "totalItensEmEstoque": 167,
  "valorTotalEstoque": 45654.30,
  "limiteEstoqueBaixo": 5,
  "produtosEstoqueBaixo": [ { "id": 3, "nome": "Headset gamer", "preco": 189.90, "quantidadeEstoque": 3, "categoriaId": 1, "categoriaNome": "Periféricos" } ]
}
```

| Campo | Cálculo |
|---|---|
| `totalProdutos` | quantidade de produtos cadastrados |
| `totalItensEmEstoque` | soma de `quantidadeEstoque` |
| `valorTotalEstoque` | soma de `preco × quantidadeEstoque` |
| `produtosEstoqueBaixo` | produtos com `quantidadeEstoque ≤ limiteEstoqueBaixo` |
| `limiteEstoqueBaixo` | valor de `Estoque:LimiteEstoqueBaixo` no `appsettings.json` (padrão 5) |

## Erros previsíveis nunca viram 500

| Entrada | Resposta |
|---|---|
| JSON malformado, corpo vazio ou tipo errado (`"preco": "abc"`) | 400 `["JSON inválido: verifique a sintaxe e os tipos dos campos enviados"]` |
| Dados fora das regras da biblioteca | 400 com a lista de mensagens |
| Categoria inexistente em um produto | 400 |
| Id inexistente em `GET/PUT/DELETE` | 404 `["Produto não encontrado"]` ou `["Categoria não encontrada"]` |
| Excluir categoria com produtos | 400 |
| Escrita sem token | 401 |

## Banco e seed

SQLite em `backend/Estoque.Api/estoque.db`. Tabelas `Categorias` e `Produtos`; índice único em `Categorias.Nome`; chave estrangeira `Produtos.CategoriaId` com `Restrict`.
Ao iniciar, a API aplica as migrations e o seed insere o que faltar (idempotente):

| Categoria | Produtos (preço · estoque) |
|---|---|
| Periféricos | Mouse sem fio (59,90 · 30), Teclado mecânico (249,90 · 15), Headset gamer (189,90 · 3) |
| Informática | Notebook 15 polegadas (3.499,00 · 8), Monitor 24 polegadas (899,00 · 4), SSD 480GB (229,90 · 25) |
| Escritório | Papel A4 resma 500 folhas (27,50 · 80), Caneta esferográfica azul (1,80 · 2) |

Com o limite 5, os produtos com estoque baixo no seed são Headset gamer (3), Monitor 24 polegadas (4) e Caneta esferográfica azul (2).
