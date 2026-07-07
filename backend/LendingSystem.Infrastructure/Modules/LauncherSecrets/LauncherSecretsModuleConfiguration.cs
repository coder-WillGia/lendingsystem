using LendingSystem.Core.Modules.LauncherSecrets.Application.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.LauncherSecrets
{
    public static class LauncherSecretsModuleConfiguration
    {
        public static IServiceCollection AddLauncherSecretsModule(this IServiceCollection services)
        {
            services.AddScoped<ISecretLauncherCodeRepository, SecretLauncherCodeRepository>();
            return services;
        }
    }
}
