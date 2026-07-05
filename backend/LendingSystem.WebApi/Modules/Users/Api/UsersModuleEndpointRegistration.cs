using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Users.Api
{
    public static class UsersModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapUsersModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new CreatePlatformUserEndpoint().MapEndpoint(app);
            new CreateTenantUserEndpoint().MapEndpoint(app);

            return app;
        }
    }
}
