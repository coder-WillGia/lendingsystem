using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public static class CustomersModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapCustomersModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new CreateCustomerEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
