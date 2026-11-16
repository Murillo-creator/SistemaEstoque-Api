# Gera os pacotes NuGet da biblioteca e coloca no feed local (backend\FeedNuGetLocal).
# Rode na raiz do repositório:  .\scripts\publicar-feed.ps1
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..\backend")
$projeto = "Estoque.Validacao\Estoque.Validacao.csproj"

New-Item -ItemType Directory -Force -Path "FeedNuGetLocal" | Out-Null

# Limpa bin/obj para cada pacote ser compilado do zero
Remove-Item -Recurse -Force "Estoque.Validacao\bin", "Estoque.Validacao\obj" -ErrorAction SilentlyContinue
Write-Host ">> Gerando versão 1.0.0 (legada)..."
dotnet pack $projeto -c Release -p:PackageVersion=1.0.0 -p:VersaoLegada=true -o FeedNuGetLocal
if ($LASTEXITCODE -ne 0) { throw "Falha ao gerar a versão 1.0.0" }

Remove-Item -Recurse -Force "Estoque.Validacao\bin", "Estoque.Validacao\obj" -ErrorAction SilentlyContinue
Write-Host ">> Gerando versão atual (a do .csproj)..."
dotnet pack $projeto -c Release -o FeedNuGetLocal
if ($LASTEXITCODE -ne 0) { throw "Falha ao gerar a versão atual" }

# Remove só o NOSSO pacote do cache global (evita erro com arquivos em uso por outras ferramentas)
$pastaPacotes = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $env:USERPROFILE ".nuget\packages" }
Remove-Item -Recurse -Force (Join-Path $pastaPacotes "estoque.validacao") -ErrorAction SilentlyContinue

Write-Host ">> Feed atualizado:"
Get-ChildItem FeedNuGetLocal
