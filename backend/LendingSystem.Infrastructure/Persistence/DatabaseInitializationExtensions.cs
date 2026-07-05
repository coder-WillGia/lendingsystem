using Microsoft.AspNetCore.Builder;

namespace LendingSystem.Infrastructure.Persistence
{
    public static class DatabaseInitializationExtensions
    {
        public static WebApplication InitializeInfrastructureDatabase(this WebApplication app)
        {
            Persistence.Seed.DatabaseBootstrapper.InitializeDatabase(app.Services);
            return app;
        }
    }
}
