using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.CollectorAppCredentials
{
    public static class CollectorAppCredentialsModuleConfiguration
    {
        public static IServiceCollection AddCollectorCredentialsModule(this IServiceCollection services)
        {
            services.AddScoped<ICollectorAppCredentialRepository, CollectorAppCredentialRepository>();
            services.AddSingleton<ICredentialHasher, HmacSha256CredentialHasher>();
            services.AddScoped<ICollectorCredentialGenerator, CollectorCredentialGenerator>();
            services.AddScoped<ILoginApkService, LoginApkService>();
            return services;
        }
    }
}
