using System;
using System.Text;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Domain.Policies;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Clients.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Infrastructure.Persistence.Seed;
using LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt;
using LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Repositories;
using LendingSystem.Infrastructure.Modules.Clients.Infrastructure;
using LendingSystem.Infrastructure.Modules.Loans.Infrastructure;
using LendingSystem.Infrastructure.Modules.Payments.Infrastructure;
using LendingSystem.Infrastructure.Modules.CashMovements.Infrastructure;
using LendingSystem.Infrastructure.Security;
using LendingSystem.WebApi.Modules.Shared.Api;
using LendingSystem.WebApi.Modules.Shared.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// 1. Load local .env file variables if present at application root
EnvLoader.Load();

var builder = WebApplication.CreateBuilder(args);

// 2. Configure Server Port dynamically from Environment Variable (PORT)
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://*:{port}");
}

// ─── OpenAPI & Endpoints ──────────────────────────────────────────────────────
builder.Services.AddOpenApi();
builder.Services.AddEndpoints();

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

// 3. Resolve JWT Settings dynamically from Environment or AppSettings (no fallback/hardcode)
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                ?? builder.Configuration["JwtSettings:SecretKey"]
                ?? throw new InvalidOperationException("JWT Secret Key is missing from configuration.");
var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                ?? builder.Configuration["JwtSettings:Issuer"]
                ?? "LendingSystem.Api";
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                  ?? builder.Configuration["JwtSettings:Audience"]
                  ?? "LendingSystem.Clients";
var jwtExpStr = Environment.GetEnvironmentVariable("JWT_EXPIRATION_MINUTES");
var jwtExpMinutes = int.TryParse(jwtExpStr, out var parsedExp) ? parsedExp : 480;

var jwtSettings = new JwtSettings
{
    SecretKey = jwtSecret,
    Issuer = jwtIssuer,
    Audience = jwtAudience,
    ExpirationMinutes = jwtExpMinutes
};
builder.Services.AddSingleton(jwtSettings);

// ─── JWT Authentication ───────────────────────────────────────────────────────
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtSettings.Issuer,
            ValidAudience            = jwtSettings.Audience,
            IssuerSigningKey         = new SymmetricSecurityKey(
                                           Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            ClockSkew                = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            // 1. Extraer JWT desde Cookie (si existe) o desde el Header (APK Móvil)
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["LendingSystem.Auth"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            },
            
            // 2. Validar que la sesión siga activa y no haya sido revocada (Sesión Única Activa)
            OnTokenValidated = async context =>
            {
                var sessionRepo = context.HttpContext.RequestServices.GetRequiredService<IUserSessionRepository>();
                var jtiClaim = context.Principal?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti)?.Value;
                
                if (string.IsNullOrEmpty(jtiClaim) || !Guid.TryParse(jtiClaim, out var sessionId))
                {
                    context.Fail("Token JWT no contiene un Session ID (jti) válido.");
                    return;
                }

                var session = await sessionRepo.GetBySessionIdAsync(sessionId);
                if (session == null || !session.IsActive || session.ExpiresAt <= DateTime.UtcNow || session.RevokedAt != null)
                {
                    context.Fail("La sesión ha sido revocada o ha expirado.");
                    return;
                }

                // Actualizar marca de actividad
                session.UpdateActivity();
                await sessionRepo.SaveChangesAsync();
            }
        };
    });

// ─── Authorization & RBAC ─────────────────────────────────────────────────────
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

// ─── HTTP Context & Tenant ────────────────────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpTenantProvider>();

// ─── Auth: password hasher, token generator, user repository ─────────────────
builder.Services.AddSingleton<IPasswordHasherService, Argon2PasswordHasherService>();
builder.Services.AddScoped<ITokenGenerator,        JwtTokenGenerator>();
builder.Services.AddScoped<IUserRepository,        UserRepository>();
builder.Services.AddScoped<ITenantRepository,      TenantRepository>();
builder.Services.AddScoped<IRoleRepository,        RoleRepository>();
builder.Services.AddScoped<IRbacRouteRepository,   RbacRouteRepository>();
builder.Services.AddScoped<IUserSessionRepository, UserSessionRepository>();
builder.Services.AddScoped<IRoleAssignmentPolicy,  RoleAssignmentPolicy>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidator>();

// 4. Resolve Database Connection string from Environment or AppSettings (no hardcode)
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
                      ?? builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? throw new InvalidOperationException("Database connection string is missing.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// ─── Unit of Work & Repositories ─────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<ICustomerRepository,     CustomerRepository>();
builder.Services.AddScoped<ILoanRepository,         LoanRepository>();
builder.Services.AddScoped<IPaymentRepository,      PaymentRepository>();
builder.Services.AddScoped<ICashMovementRepository, CashMovementRepository>();

// ─── MediatR ─────────────────────────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(LendingSystem.Core.Modules.Clients.Domain.Entities.Customer).Assembly));

// ─── Build ────────────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors("BlazorClient");

// Order matters: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

// ─── Database: create tables + seed on startup ───────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
    
    // Programmatic DB synchronization: Ensure rbac_routes and user_sessions tables exist
    dbContext.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS rbac_routes (
            id UUID PRIMARY KEY,
            path VARCHAR(250) NOT NULL UNIQUE,
            name VARCHAR(100) NOT NULL,
            is_landing BOOLEAN NOT NULL DEFAULT FALSE,
            permission_id UUID NOT NULL REFERENCES rbac_permissions(id) ON DELETE CASCADE,
            created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
            updated_at TIMESTAMP WITH TIME ZONE
        );

        CREATE TABLE IF NOT EXISTS user_sessions (
            id UUID PRIMARY KEY,
            user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
            session_id UUID NOT NULL UNIQUE,
            created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
            expires_at TIMESTAMP WITH TIME ZONE NOT NULL,
            revoked_at TIMESTAMP WITH TIME ZONE,
            is_active BOOLEAN NOT NULL DEFAULT TRUE,
            device_id TEXT,
            device_name TEXT,
            ip_address VARCHAR(45),
            user_agent TEXT,
            last_activity_at TIMESTAMP WITH TIME ZONE,
            updated_at TIMESTAMP WITH TIME ZONE
        );
    ");
    
    DatabaseSeeder.Seed(dbContext);
}

// ─── Minimal API endpoints ────────────────────────────────────────────────────
app.MapEndpoints();

app.Run();