using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public static class CustomersModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapCustomersModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new CreateCustomerEndpoint().MapEndpoint(app);
            new GetCustomersEndpoint().MapEndpoint(app);
            new GetCustomerDetailEndpoint().MapEndpoint(app);
            new UpdateCustomerEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
