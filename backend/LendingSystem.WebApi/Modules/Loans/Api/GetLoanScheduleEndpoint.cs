using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public class GetLoanScheduleEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/loans/{id:guid}/schedule", Handle)
               .WithName("GetLoanSchedule")
               .WithTags("Loans")
               .RequirePermission("loans.read")
               .WithSummary("Obtiene los detalles del cronograma de cuotas y estado de pagos de un préstamo específico.")
               .Produces<LoanScheduleDto>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status404NotFound);
        }

        private static async Task<IResult> Handle(
            Guid id,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            // Resolver tenant_id del usuario logueado
            var tenantIdClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            var query = new GetLoanScheduleQuery(tenantId, id);
            var schedule = await mediator.Send(query, ct);

            if (schedule == null)
            {
                return Results.NotFound(new { Message = "El préstamo solicitado no existe o pertenece a otra empresa." });
            }

            return Results.Ok(schedule);
        }
    }
}
