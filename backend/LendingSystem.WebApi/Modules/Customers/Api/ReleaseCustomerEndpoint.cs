using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.ReleaseCustomer;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed class ReleaseCustomerEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/v1/tenant/customers/{id}/reserve", Handle)
               .WithName("ReleaseCustomer")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Cancela o libera la reserva temporal en ruta de un cliente.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromRoute] Guid id,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa del colector autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            if (string.IsNullOrEmpty(collectorClaim) || !Guid.TryParse(collectorClaim, out var collectorId))
            {
                return Results.BadRequest(new { Message = "Solo los cobradores con cuentas de colector asignadas pueden cancelar reservas de ruta." });
            }

            var command = new ReleaseCustomerCommand(
                TenantId: tenantId,
                CustomerId: id,
                CollectorId: collectorId
            );

            var result = await mediator.Send(command, ct);
            if (!result.IsSuccess)
            {
                if (result.ErrorType == ResultErrorType.Unauthorized)
                {
                    return Results.Json(new { Message = result.ErrorMessage }, statusCode: StatusCodes.Status403Forbidden);
                }
                return Results.BadRequest(new { Message = result.ErrorMessage });
            }

            return Results.Ok(new { Message = "Reserva en ruta liberada correctamente." });
        }
    }
}
