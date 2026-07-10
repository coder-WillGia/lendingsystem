using System;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Infrastructure;
using LendingSystem.WebApi.Modules.Shared.Api;
using LendingSystem.WebApi.Modules.Shared.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

// 1. Load local .env file variables if present at application root
EnvLoader.Load();

var builder = WebApplication.CreateBuilder(args);

// 2. Configure Server Port dynamically from Environment Variable (PORT)
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://*:{port}");
}

// ─── OpenAPI & Custom Endpoint Mapping ─────────────────────────────────────────
builder.Services.AddOpenApi();

// Configurar política de CORS para permitir cookies desde el Frontend (dinámico desde FRONTEND_URL, requerido)
var allowedOrigin = Environment.GetEnvironmentVariable("FRONTEND_URL");
if (string.IsNullOrWhiteSpace(allowedOrigin))
{
    throw new InvalidOperationException("La variable de entorno 'FRONTEND_URL' no está configurada en las variables de entorno.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        policy.WithOrigins(allowedOrigin)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // Obligatorio para permitir el envío de cookies HttpOnly
    });
});



// ─── HTTP Context & Tenant Provider ───────────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpTenantProvider>();

// ─── Infrastructure Services registration (JWT, Repositories, DB context) ──────
builder.Services.AddInfrastructureServices(builder.Configuration);

// ─── Fluent Validation scan ───────────────────────────────────────────────────
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidator>();

// ─── MediatR assembly registration (Screaming Feature Assemblies) ─────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(LendingSystem.Core.Modules.Customers.Domain.Customer).Assembly));

// ─── Build Application ────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("BlazorClient");

// Order matters: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

// ─── Map Minimal API Endpoints (Vertical Slices) ──────────────────────────────
app.MapEndpoints();

// ─── Auto-Apply Migrations and Seed Data (Production First) ──────────────
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var configuration = services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
        var context = services.GetRequiredService<LendingSystem.Infrastructure.Persistence.ApplicationDbContext>();
        
        // 1. Leer variables de configuración
        bool autoMigrate = configuration.GetValue<bool>("AUTO_MIGRATE", false);
        bool seedMasterData = configuration.GetValue<bool>("SEED_MASTER_DATA", false);
        
        // 2. Ejecutar migraciones si está activo
        if (autoMigrate)
        {
            context.Database.Migrate();
        }
        
        // 3. Ejecutar datos maestros si está activo (idempotente)
        if (seedMasterData)
        {
            LendingSystem.Infrastructure.Persistence.Seed.DatabaseSeeder.SeedMasterData(context);
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<Microsoft.Extensions.Logging.ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error en la inicialización o sembrado de la base de datos.");
    }
}

app.Run();
