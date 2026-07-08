# ==========================================
# ETAPA 1: COMPILACIÓN (Builder)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copiar archivos de definición de proyectos para restaurar dependencias
COPY LendingSystem.Core/LendingSystem.Core.csproj LendingSystem.Core/
COPY LendingSystem.Infrastructure/LendingSystem.Infrastructure.csproj LendingSystem.Infrastructure/
COPY LendingSystem.WebApi/LendingSystem.WebApi.csproj LendingSystem.WebApi/

# Restaurar paquetes de la solución
RUN dotnet restore LendingSystem.WebApi/LendingSystem.WebApi.csproj

# Copiar el código fuente y compilar
COPY . .
RUN dotnet publish LendingSystem.WebApi/LendingSystem.WebApi.csproj -c Release -o /app/publish

# ==========================================
# ETAPA 2: IMAGEN DE PRODUCCIÓN (Runner)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runner
WORKDIR /app

# Instalar soporte de internacionalización para Alpine (necesario para fechas y moneda en Postgres)
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# Copiar compilado final
COPY --from=build /app/publish .

# Puerto expuesto dinámicamente por Railway
EXPOSE 5000

# Comando para iniciar el backend
ENTRYPOINT ["dotnet", "LendingSystem.WebApi.dll"]
