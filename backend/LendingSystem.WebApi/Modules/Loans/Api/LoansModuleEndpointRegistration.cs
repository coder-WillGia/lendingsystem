using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public static class LoansModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapLoansModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new CreateLoanEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
