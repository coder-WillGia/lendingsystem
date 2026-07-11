# reset-db.ps1
# Script para reiniciar la base de datos de forma nativa en .NET

Write-Host "1. Borrando base de datos..." -ForegroundColor Red
dotnet ef database drop --project LendingSystem.Infrastructure/LendingSystem.Infrastructure.csproj --startup-project LendingSystem.WebApi/LendingSystem.WebApi.csproj --force

Write-Host "2. Recreando base de datos vacia en Neon..." -ForegroundColor Yellow
psql "postgres://neondb_owner:npg_sbvmwKtFq72U@ep-odd-shape-am8uq685-pooler.c-5.us-east-1.aws.neon.tech/postgres?sslmode=require" -c "CREATE DATABASE lendingsystem;"

Write-Host "3. Aplicando migraciones..." -ForegroundColor Green
dotnet ef database update --project LendingSystem.Infrastructure/LendingSystem.Infrastructure.csproj --startup-project LendingSystem.WebApi/LendingSystem.WebApi.csproj

Write-Host "¡Base de datos reiniciada con exito!" -ForegroundColor Green
