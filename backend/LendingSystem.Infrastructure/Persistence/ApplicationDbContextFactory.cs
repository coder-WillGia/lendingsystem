using System;
using System.IO;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace LendingSystem.Infrastructure.Persistence
{
    public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var webApiPath = ResolveWebApiPath();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(webApiPath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
                ?? configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString) || connectionString == "DATABASE_URL_PLACEHOLDER")
            {
                connectionString = "Host=localhost;Port=5432;Database=lending_system;Username=postgres;Password=postgres";
            }

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseNpgsql(connectionString, o => o.MigrationsHistoryTable("__ef_migrations_history"));

            return new ApplicationDbContext(optionsBuilder.Options, new DesignTimeTenantProvider());
        }

        private static string ResolveWebApiPath()
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var candidatePaths = new[]
            {
                Path.Combine(currentDirectory, "backend", "LendingSystem.WebApi"),
                Path.Combine(currentDirectory, "LendingSystem.WebApi"),
                Path.Combine(currentDirectory, "..", "LendingSystem.WebApi")
            };

            foreach (var candidatePath in candidatePaths)
            {
                if (Directory.Exists(candidatePath))
                {
                    return Path.GetFullPath(candidatePath);
                }
            }

            throw new DirectoryNotFoundException("Could not resolve the LendingSystem.WebApi path for design-time DbContext creation.");
        }

        private sealed class DesignTimeTenantProvider : ITenantProvider
        {
            public Guid? GetTenantId() => null;
        }
    }
}
