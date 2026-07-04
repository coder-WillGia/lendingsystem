using System;
using System.Net.Http;
using LendingSystem.Frontend;
using LendingSystem.Frontend.Components;
using LendingSystem.Frontend.Services;
using LendingSystem.Frontend.State;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Razor components with Interactive Server support
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Load environment variables from frontend/.env file
EnvLoader.Load();

// Configure Frontend Server Port from environment variables (.env)
var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL");
if (string.IsNullOrWhiteSpace(frontendUrl))
{
    throw new InvalidOperationException("La variable de entorno 'FRONTEND_URL' no está configurada en el archivo frontend/.env.");
}
builder.WebHost.UseUrls(frontendUrl);

// 2. Add Infrastructure & Core Services for Blazor Frontend
var backendUrl = Environment.GetEnvironmentVariable("BACKEND_URL");
if (string.IsNullOrWhiteSpace(backendUrl))
{
    throw new InvalidOperationException("La variable de entorno 'BACKEND_URL' no está configurada en el archivo frontend/.env.");
}
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(backendUrl) });
builder.Services.AddScoped<AuthState>();
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SuperAdminTenantService>();
builder.Services.AddScoped<RoleService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
