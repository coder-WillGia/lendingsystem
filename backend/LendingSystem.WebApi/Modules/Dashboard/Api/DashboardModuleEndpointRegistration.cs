using LendingSystem.WebApi.Modules.Dashboard.Api;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Dashboard.Api
{
    public static class DashboardModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapDashboardModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new GetDashboardSummaryEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
