using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Infrastructure.Modules.Collectors.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.Collectors
{
    public static class CollectorsModuleConfiguration
    {
        public static IServiceCollection AddCollectorsModule(this IServiceCollection services)
        {
            services.AddScoped<ICollectorRepository, CollectorRepository>();
            return services;
        }
    }
}
