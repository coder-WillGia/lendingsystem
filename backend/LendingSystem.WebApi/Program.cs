using System;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Infrastructure;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.WebApi.Modules.Shared.Api;
using LendingSystem.WebApi.Modules.Shared.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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

// Configurar política de CORS para permitir cookies desde el Frontend (puerto 5001)
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        policy.WithOrigins("http://localhost:5001")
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

// ─── Database Initialization & Startup Seed ──────────────────────────────────
app.InitializeInfrastructureDatabase();

// ─── Map Minimal API Endpoints (Vertical Slices) ──────────────────────────────
app.MapEndpoints();

app.Run();
