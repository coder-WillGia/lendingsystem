using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Auth.Domain.Policies;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt;
using LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.Auth
{
    public static class AuthModuleConfiguration
    {
        public static IServiceCollection AddAuthModule(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository,        UserRepository>();
            services.AddScoped<ITenantRepository,      TenantRepository>();
            services.AddScoped<IRoleRepository,        RoleRepository>();
            services.AddScoped<IRbacRouteRepository,   RbacRouteRepository>();
            services.AddScoped<IUserSessionRepository, UserSessionRepository>();
            services.AddScoped<IRoleAssignmentPolicy,  RoleAssignmentPolicy>();
            services.AddScoped<ITokenGenerator,        JwtTokenGenerator>();

            return services;
        }
    }
}
