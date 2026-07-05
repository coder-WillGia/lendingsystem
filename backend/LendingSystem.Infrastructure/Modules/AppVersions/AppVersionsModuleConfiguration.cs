using LendingSystem.Core.Modules.AppVersions.Application.Ports;
using LendingSystem.Infrastructure.Modules.AppVersions.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.AppVersions
{
    public static class AppVersionsModuleConfiguration
    {
        public static IServiceCollection AddAppVersionsModule(this IServiceCollection services)
        {
            services.AddScoped<IAppVersionRepository, AppVersionRepository>();
            return services;
        }
    }
}
