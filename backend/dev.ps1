# Script de desarrollo - LendingSystem Backend
# Uso: .\dev.ps1

Write-Host ""
Write-Host "===============================" -ForegroundColor Cyan
Write-Host "  LendingSystem Backend .NET 10" -ForegroundColor Cyan
Write-Host "===============================" -ForegroundColor Cyan
Write-Host ""

# dotnet run --project "$PSScriptRoot/LendingSystem.WebApi/"
dotnet watch --project "$PSScriptRoot/LendingSystem.WebApi/"
