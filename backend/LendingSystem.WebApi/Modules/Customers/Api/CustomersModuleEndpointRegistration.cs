using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public static class CustomersModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapCustomersModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new CreateCustomerEndpoint().MapEndpoint(app);
            new PreviewCustomerAddressEndpoint().MapEndpoint(app);
            new GetCustomersEndpoint().MapEndpoint(app);
            new GetNearbyCustomersEndpoint().MapEndpoint(app);
            new ReserveCustomerEndpoint().MapEndpoint(app);
            new ReleaseCustomerEndpoint().MapEndpoint(app);
            new GetActiveRouteEndpoint().MapEndpoint(app);
            new AllowRemotePaymentEndpoint().MapEndpoint(app);
            new GetCustomerDetailEndpoint().MapEndpoint(app);
            new UpdateCustomerEndpoint().MapEndpoint(app);
            new DeleteCustomerEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
