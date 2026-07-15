using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.GetActiveRoute;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed class GetActiveRouteEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            // Registrar ruta GET para que la app móvil consulte la ruta de cobro activa del cobrador logueado
            app.MapGet("/api/v1/tenant/customers/active-route", Handle)
               .WithName("GetActiveRoute")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Obtiene los datos consolidados del cliente y la reserva en ruta del cobrador autenticado (si tiene alguna activa).")
               .Produces<ActiveRouteDto>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromQuery] double? latitude,
            [FromQuery] double? longitude,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id del token JWT del usuario logueado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa del colector autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Extraer collector_id del token (es obligatorio, ya que solo los cobradores tienen rutas de cobro activas)
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            if (string.IsNullOrEmpty(collectorClaim) || !Guid.TryParse(collectorClaim, out var collectorId))
            {
                return Results.BadRequest(new { Message = "Solo las cuentas de colector asignadas pueden tener rutas activas de cobro." });
            }

            // 3. Enviar consulta a MediatR
            var query = new GetActiveRouteQuery(
                TenantId: tenantId,
                CollectorId: collectorId,
                CollectorLatitude: latitude,
                CollectorLongitude: longitude
            );

            var result = await mediator.Send(query, ct);
            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { Message = result.ErrorMessage });
            }

            // Devuelve el objeto de la ruta (o null si no hay bloqueo activo) con código 200 OK
            return Results.Ok(result.Value);
        }
    }
}
