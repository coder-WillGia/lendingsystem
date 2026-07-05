using LendingSystem.Infrastructure.Modules;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddPersistenceInfrastructure(configuration)
                .AddAuthenticationInfrastructure(configuration)
                .AddAuthorizationInfrastructure()
                .AddFeatureModules();

            return services;
        }
    }
}
