using System;
using System.IO;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LendingSystem.Infrastructure.Persistence
{
    public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            LoadEnvironmentVariablesFromDotEnv();
            var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");

            if (string.IsNullOrWhiteSpace(connectionString) || connectionString == "DATABASE_URL_PLACEHOLDER")
            {
                throw new InvalidOperationException(
                    "No se pudo resolver DATABASE_URL desde backend/.env o desde las variables de entorno del sistema. Verifica que exista, que no use un placeholder y que tenga una cadena de conexión valida.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseNpgsql(connectionString, o => o.MigrationsHistoryTable("__ef_migrations_history"));

            return new ApplicationDbContext(optionsBuilder.Options, new DesignTimeTenantProvider());
        }

        private static void LoadEnvironmentVariablesFromDotEnv()
        {
            var backendRootPath = ResolveBackendRootPath();
            var envFilePath = Path.Combine(backendRootPath, ".env");

            if (!File.Exists(envFilePath))
            {
                throw new DirectoryNotFoundException(
                    "No se encontro backend/.env para el contexto de diseno de Entity Framework. Asegurate de que el archivo exista y que el comando se ejecute desde el workspace correcto.");
            }

            foreach (var line in File.ReadAllLines(envFilePath))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                {
                    continue;
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex < 1)
                {
                    continue;
                }

                var key = line[..separatorIndex].Trim();
                var value = line[(separatorIndex + 1)..].Trim();

                if (value.StartsWith("\"", StringComparison.Ordinal) && value.EndsWith("\"", StringComparison.Ordinal) && value.Length >= 2)
                {
                    value = value[1..^1];
                }
                else if (value.StartsWith("'", StringComparison.Ordinal) && value.EndsWith("'", StringComparison.Ordinal) && value.Length >= 2)
                {
                    value = value[1..^1];
                }

                if (!string.IsNullOrWhiteSpace(key))
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }

        private static string ResolveBackendRootPath()
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var candidatePaths = new[]
            {
                Path.Combine(currentDirectory, "backend"),
                currentDirectory,
                Path.Combine(currentDirectory, "..")
            };

            foreach (var candidatePath in candidatePaths)
            {
                var fullPath = Path.GetFullPath(candidatePath);
                if (File.Exists(Path.Combine(fullPath, ".env")))
                {
                    return fullPath;
                }
            }

            throw new DirectoryNotFoundException(
                "No se encontró backend/.env para el contexto de diseño de Entity Framework. Asegúrate de que el archivo exista y que el comando se ejecute desde el workspace correcto.");
        }

        private sealed class DesignTimeTenantProvider : ITenantProvider
        {
            public Guid? GetTenantId() => null;
        }
    }
}
