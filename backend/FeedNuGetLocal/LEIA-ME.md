# Feed NuGet local (`FeedLocal`)

Pasta configurada em `backend/nuget.config`. Deve conter os pacotes da biblioteca de validação:

| Pacote | O que contém | Por que esse número (SemVer) |
|---|---|---|
| `Estoque.Validacao.1.0.0.nupkg` | `ValidadorProduto` (nome, preço, quantidade) | primeira versão estável |
| `Estoque.Validacao.1.1.0.nupkg` | + `ValidadorCategoria` (nome, descrição) | funcionalidade **nova e compatível** → sobe o **MINOR** |

Regra usada: `MAJOR.MINOR.PATCH` — MAJOR quebra compatibilidade, MINOR adiciona recurso compatível, PATCH corrige bug.

Para gerar (ou regerar) os pacotes, na raiz do repositório:

```bash
./scripts/publicar-feed.sh        # Git Bash / Linux / macOS
.\scripts\publicar-feed.ps1       # Windows PowerShell
```

Depois faça commit dos `.nupkg` (são um entregável do trabalho).
