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
            services.AddScoped<LendingSystem.Core.Modules.Collectors.Application.Services.ICollectorProvisioningService, LendingSystem.Core.Modules.Collectors.Application.Services.CollectorProvisioningService>();
            return services;
        }
    }
}
