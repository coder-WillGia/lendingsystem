using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.CashBox.Api
{
    public static class CashBoxModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapCashBoxModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new OpenCashSessionEndpoint().MapEndpoint(app);
            new GetCurrentCashSessionEndpoint().MapEndpoint(app);
            new CloseCashSessionEndpoint().MapEndpoint(app);
            new GetCollectorsCashSummaryEndpoint().MapEndpoint(app);
            new GetCashBoxSettingsEndpoint().MapEndpoint(app);
            new UpsertCashBoxSettingsEndpoint().MapEndpoint(app);
            new CreateCashInflowEndpoint().MapEndpoint(app);
            new CreateCashOutflowEndpoint().MapEndpoint(app);

            return app;
        }
    }
}
