param(
    [Parameter(Mandatory=$true)][string]$GameVersion
)
$ErrorActionPreference = "Stop"
Write-Host "Updating offsets for Elden Ring $GameVersion" -ForegroundColor Yellow
$offsetsDir = Join-Path $PSScriptRoot "..\src-native\offsets"
$target = Join-Path $offsetsDir "eldenring-$GameVersion.json"
if (-not (Test-Path $target)) {
    Copy-Item (Join-Path $offsetsDir "eldenring-1.16.1.json") $target
    Write-Host "Created stub offset table: $target" -ForegroundColor Green
} else {
    Write-Host "Offset table already exists: $target" -ForegroundColor Cyan
}