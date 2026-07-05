using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using LendingSystem.WebApi.Modules.Auth.Api;
using LendingSystem.WebApi.Modules.Customers.Api;
using LendingSystem.WebApi.Modules.Loans.Api;
using LendingSystem.WebApi.Modules.Payments.Api;
using LendingSystem.WebApi.Modules.Users.Api;

namespace LendingSystem.WebApi.Modules.Shared.Api
{
    public static class EndpointExtensions
    {
        public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapAuthModuleEndpoints();
            app.MapCustomersModuleEndpoints();
            app.MapLoansModuleEndpoints();
            app.MapPaymentsModuleEndpoints();
            app.MapUsersModuleEndpoints();

            return app;
        }
    }
}
