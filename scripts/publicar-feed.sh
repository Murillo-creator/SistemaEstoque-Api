#!/usr/bin/env bash
# Gera os pacotes NuGet da biblioteca e coloca no feed local (backend/FeedNuGetLocal).
#   1.0.0                         -> somente ValidadorProduto (-p:VersaoLegada=true remove o ValidadorCategoria)
#   versão atual do .csproj (1.1.0 ou superior) -> todos os validadores
# Rode na raiz do repositório:  ./scripts/publicar-feed.sh
set -euo pipefail

cd "$(dirname "$0")/../backend"
PROJETO="Estoque.Validacao/Estoque.Validacao.csproj"

mkdir -p FeedNuGetLocal

# Limpa bin/obj para cada pacote ser compilado do zero
rm -rf Estoque.Validacao/bin Estoque.Validacao/obj
echo ">> Gerando versão 1.0.0 (legada)..."
dotnet pack "$PROJETO" -c Release -p:PackageVersion=1.0.0 -p:VersaoLegada=true -o FeedNuGetLocal

rm -rf Estoque.Validacao/bin Estoque.Validacao/obj
echo ">> Gerando versão atual (a do .csproj)..."
dotnet pack "$PROJETO" -c Release -o FeedNuGetLocal

# Remove só o NOSSO pacote do cache global, para o NuGet não reutilizar uma versão antiga do mesmo número
# (evitamos "dotnet nuget locals all --clear": ele falha se outra ferramenta estiver usando o cache)
PASTA_PACOTES="${NUGET_PACKAGES:-$HOME/.nuget/packages}"
rm -rf "$PASTA_PACOTES/estoque.validacao" || true

echo ">> Feed atualizado:"
ls -1 FeedNuGetLocal
