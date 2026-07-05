using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Security
{
    public static class AuthorizationDependencyInjection
    {
        public static IServiceCollection AddAuthorizationInfrastructure(this IServiceCollection services)
        {
            services.AddAuthorization();
            services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

            return services;
        }
    }
}
