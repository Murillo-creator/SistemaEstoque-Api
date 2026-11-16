#!/usr/bin/env bash
# PLANO B: use somente se as migrations que já vêm no projeto derem erro
# (ex.: "The model for context 'EstoqueDbContext' has pending changes").
# Apaga as migrations e o banco e cria UMA migration nova a partir do modelo atual.
# Para manter >= 2 migrations (R5), faça depois uma evolução do modelo e rode:
#   dotnet ef migrations add NomeDaEvolucao --project Estoque.Api --startup-project Estoque.Api --output-dir Migrations
# Pré-requisitos: feed gerado (scripts/publicar-feed.sh) e  dotnet tool install --global dotnet-ef
set -euo pipefail

cd "$(dirname "$0")/../backend"

rm -rf Estoque.Api/Migrations Estoque.Api/estoque.db Estoque.Api/estoque.db-shm Estoque.Api/estoque.db-wal
dotnet ef migrations add CriacaoInicial --project Estoque.Api --startup-project Estoque.Api --output-dir Migrations
dotnet ef database update --project Estoque.Api --startup-project Estoque.Api
echo ">> Pronto. Migrations recriadas."
