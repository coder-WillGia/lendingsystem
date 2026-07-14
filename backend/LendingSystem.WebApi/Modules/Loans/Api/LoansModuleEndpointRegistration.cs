using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public static class LoansModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapLoansModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new CreateLoanEndpoint().MapEndpoint(app);
            new SimulateLoanEndpoint().MapEndpoint(app);
            new GetLoanConfigurationsEndpoint().MapEndpoint(app);
            new GetTenantLoansEndpoint().MapEndpoint(app);
            new GetLoanScheduleEndpoint().MapEndpoint(app);
            new GetActiveLoansByCustomerEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
