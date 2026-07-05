using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LendingSystem.Infrastructure.Persistence.Seed
{
    public static class DatabaseBootstrapper
    {
        public static void InitializeDatabase(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            EnsureEfSchema(dbContext);
            EnsureProgrammaticTables(dbContext);
            SeedReferenceData(dbContext);
        }

        private static void EnsureEfSchema(ApplicationDbContext dbContext)
        {
            dbContext.Database.EnsureCreated();
        }

        private static void EnsureProgrammaticTables(ApplicationDbContext dbContext)
        {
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
        }

        private static void SeedReferenceData(ApplicationDbContext dbContext)
        {
            DatabaseSeeder.Seed(dbContext);
        }
    }
}
