# PLANO B: use somente se as migrations que já vêm no projeto derem erro.
# Rode na raiz do repositório:  .\scripts\recriar-migrations.ps1
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..\backend")

Remove-Item -Recurse -Force "Estoque.Api\Migrations", "Estoque.Api\estoque.db", "Estoque.Api\estoque.db-shm", "Estoque.Api\estoque.db-wal" -ErrorAction SilentlyContinue
dotnet ef migrations add CriacaoInicial --project Estoque.Api --startup-project Estoque.Api --output-dir Migrations
if ($LASTEXITCODE -ne 0) { throw "Falha ao criar a migration" }
dotnet ef database update --project Estoque.Api --startup-project Estoque.Api
Write-Host ">> Pronto. Migrations recriadas."
