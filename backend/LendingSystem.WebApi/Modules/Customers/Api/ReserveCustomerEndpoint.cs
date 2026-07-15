using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.ReserveCustomer;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed record ReserveCustomerRequest(
        double? Latitude,
        double? Longitude,
        bool? Confirm
    );

    public sealed class ReserveCustomerEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/customers/{id}/reserve", Handle)
               .WithName("ReserveCustomer")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Reserva temporalmente a un cliente para cobro en ruta por parte del cobrador autenticado.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status409Conflict)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromRoute] Guid id,
            [FromBody] ReserveCustomerRequest request,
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
                return Results.BadRequest(new { Message = "Solo los cobradores con cuentas de colector asignadas pueden realizar reservas de ruta." });
            }

            var command = new ReserveCustomerCommand(
                TenantId: tenantId,
                CustomerId: id,
                CollectorId: collectorId,
                CollectorLatitude: request.Latitude,
                CollectorLongitude: request.Longitude,
                Confirm: request.Confirm ?? false,
                DurationInMinutes: 30
            );

            var result = await mediator.Send(command, ct);
            if (!result.IsSuccess)
            {
                if (result.ErrorType == ResultErrorType.Conflict)
                {
                    return Results.Conflict(new { Message = result.ErrorMessage });
                }
                if (result.ErrorType == ResultErrorType.NotFound)
                {
                    return Results.NotFound(new { Message = result.ErrorMessage });
                }
                return Results.BadRequest(new { Message = result.ErrorMessage });
            }

            return Results.Ok(result.Value);
        }
    }
}
