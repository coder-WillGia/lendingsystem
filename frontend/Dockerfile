# ==========================================
# ETAPA 1: COMPILACIÓN (Builder)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copiar definición del proyecto y restaurar dependencias
COPY LendingSystem.Frontend.csproj ./
RUN dotnet restore LendingSystem.Frontend.csproj

# Copiar el código fuente y compilar
COPY . .
RUN dotnet publish LendingSystem.Frontend.csproj -c Release -o /app/publish

# ==========================================
# ETAPA 2: IMAGEN DE PRODUCCIÓN (Runner)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runner
WORKDIR /app

# Instalar soporte de internacionalización para Alpine
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# Copiar compilado final
COPY --from=build /app/publish .

# Comando de inicio del frontend Blazor Server
ENTRYPOINT ["dotnet", "LendingSystem.Frontend.dll"]
