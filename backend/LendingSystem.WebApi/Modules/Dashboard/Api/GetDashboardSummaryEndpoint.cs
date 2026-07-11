using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Dashboard.Application.UseCases.GetDashboardSummary;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Dashboard.Api
{
    public sealed class GetDashboardSummaryEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/dashboard/summary", Handle)
               .WithName("GetDashboardSummary")
               .WithTags("Dashboard")
               .RequirePermission("tenant.dashboard.view")
               .Produces<LendingSystem.Core.Modules.Dashboard.Domain.Models.DashboardSummary>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde los claims del usuario autenticado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Ejecutar la Query
            var query = new GetDashboardSummaryQuery(tenantId);
            var result = await mediator.Send(query, ct);

            return Results.Ok(result);
        }
    }
}
