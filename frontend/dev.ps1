# Script de desarrollo - LendingSystem Frontend
# Uso: .\dev.ps1

Write-Host ""
Write-Host "================================" -ForegroundColor Green
Write-Host "  LendingSystem Frontend .NET 10" -ForegroundColor Green
Write-Host "================================" -ForegroundColor Green
Write-Host ""

dotnet watch --project "$PSScriptRoot/LendingSystem.Frontend.csproj"
