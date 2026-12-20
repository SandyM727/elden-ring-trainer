$ErrorActionPreference = "Stop"
Write-Host "Building Elden Ring Trainer (Release)..." -ForegroundColor Cyan
dotnet restore EldenRingTrainer.sln
dotnet build EldenRingTrainer.sln -c Release --no-restore
dotnet test tests/EldenRingTrainer.Tests.csproj -c Release --no-build
$outDir = Join-Path $PSScriptRoot "..\artifacts\release"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
Copy-Item "src\shell\bin\Release\net8.0-windows\win-x64\publish\*" $outDir -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "Release artifacts at $outDir" -ForegroundColor Green