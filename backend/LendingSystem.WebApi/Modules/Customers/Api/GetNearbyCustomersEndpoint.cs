using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases.GetNearbyCustomers;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed class GetNearbyCustomersEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/customers/nearby", Handle)
               .WithName("GetNearbyCustomers")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Lista los clientes activos más cercanos a la ubicación geográfica dada, ordenados por distancia de menor a mayor.")
               .Produces<PagedResult<NearbyCustomerDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromQuery] double? latitude,
            [FromQuery] double? longitude,
            [FromQuery] double? radiusInMeters,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde el JWT del usuario logueado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(
                    new { Message = "No se pudo identificar la empresa del colector/administrador autenticado." },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // Extract collector_id if present in claims
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            Guid? collectorId = null;
            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedId))
            {
                collectorId = parsedId;
            }

            // 2. Validar coordenadas requeridas
            if (!latitude.HasValue || !longitude.HasValue)
            {
                return Results.BadRequest(new { Message = "Debe proporcionar obligatoriamente los parámetros de consulta 'latitude' y 'longitude' para calcular las distancias." });
            }

            // Establecer valores por defecto para paginación
            int pageNumber = (page ?? 1) <= 0 ? 1 : (page ?? 1);
            int size = (pageSize ?? 10) <= 0 ? 10 : (pageSize ?? 10);

            // 3. Enviar consulta a MediatR
            var query = new GetNearbyCustomersQuery(
                TenantId: tenantId,
                CurrentCollectorId: collectorId,
                Latitude: latitude.Value,
                Longitude: longitude.Value,
                RadiusInMeters: radiusInMeters,
                Page: pageNumber,
                PageSize: size
            );

            var result = await mediator.Send(query, ct);
            return Results.Ok(result);
        }
    }
}
