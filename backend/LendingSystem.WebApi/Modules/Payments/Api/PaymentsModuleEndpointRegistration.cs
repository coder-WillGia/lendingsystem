using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Payments.Api
{
    public static class PaymentsModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapPaymentsModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new ProcessPaymentEndpoint().MapEndpoint(app);
            new GetPaymentsHistoryEndpoint().MapEndpoint(app);
            return app;
        }
    }
}

