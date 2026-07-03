using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Clients.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Infrastructure.Persistence.Seed;
using LendingSystem.Infrastructure.Modules.Clients.Infrastructure;
using LendingSystem.Infrastructure.Modules.Loans.Infrastructure;
using LendingSystem.Infrastructure.Modules.Payments.Infrastructure;
using LendingSystem.Infrastructure.Modules.CashMovements.Infrastructure;
using LendingSystem.Infrastructure.Security;
using LendingSystem.WebApi.Modules.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddEndpoints();
builder.Services.AddAuthorization();

// Register HTTP Context Accessor for tenant retrieval
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpTenantProvider>();

// Register RBAC requirement handlers
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

// Configure PostgreSQL DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Unit of Work and Repositories
builder.Services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<ICashMovementRepository, CashMovementRepository>();

// Register MediatR from the Core assembly
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LendingSystem.Core.Modules.Clients.Domain.Entities.Customer).Assembly));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

// Ensure the database is created directly from models (Prisma db push equivalent)
// Then run the minimum technical seed (roles, permissions, platform admin)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
    DatabaseSeeder.Seed(dbContext);
}

// Natively map all Minimal API Endpoint slices
app.MapEndpoints();

app.Run();