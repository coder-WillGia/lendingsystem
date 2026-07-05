using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public static class AuthModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapAuthModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new LoginEndpoint().MapEndpoint(app);
            new LogoutEndpoint().MapEndpoint(app);
            new MeEndpoint().MapEndpoint(app);
            new GetMyRoutesEndpoint().MapEndpoint(app);
            new GetTenantsEndpoint().MapEndpoint(app);
            new GetTenantDetailEndpoint().MapEndpoint(app);
            new CreateTenantEndpoint().MapEndpoint(app);
            new AssignableRolesEndpoint().MapEndpoint(app);

            return app;
        }
    }
}
