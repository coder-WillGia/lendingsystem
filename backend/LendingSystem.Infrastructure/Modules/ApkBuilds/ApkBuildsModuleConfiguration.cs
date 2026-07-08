using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.ApkBuilds
{
    public static class ApkBuildsModuleConfiguration
    {
        public static IServiceCollection AddApkBuildsModule(this IServiceCollection services)
        {
            // Registrar HttpClients y sus servicios
            services.AddHttpClient<IGitHubActionsService, GitHubActionsService>();
            services.AddHttpClient<ICloudinaryService, CloudinaryService>();

            // Registrar Repositorio
            services.AddScoped<IApkBuildRepository, ApkBuildRepository>();

            // Registrar Background Cleaner Job
            services.AddHostedService<ApkCleanupHostedService>();

            return services;
        }
    }
}
