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
    /// <summary>
    /// Modelo de datos enviado en el cuerpo de la petición (JSON Body) para consultar clientes cercanos.
    /// </summary>
    public sealed record GetNearbyCustomersRequest(
        /// <summary>
        /// Coordenada de latitud actual del cobrador (Obligatorio, no nulo).
        /// </summary>
        double? Latitude,

        /// <summary>
        /// Coordenada de longitud actual del cobrador (Obligatorio, no nulo).
        /// </summary>
        double? Longitude,

        /// <summary>
        /// Radio de búsqueda en metros. Si se omite, buscará sin límite de distancia (Opcional).
        /// </summary>
        double? RadiusInMeters,

        /// <summary>
        /// Número de página de la consulta (Obligatorio, debe ser mayor o igual a 1).
        /// </summary>
        int? Page,

        /// <summary>
        /// Cantidad de clientes a listar por página (Obligatorio, debe ser mayor o igual a 1).
        /// </summary>
        int? PageSize
    );

    public sealed class GetNearbyCustomersEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            // Cambiado a MapPost para poder recibir el payload en el Body (JSON) y evitar enviar coordenadas sensibles en la URL
            app.MapPost("/api/v1/tenant/customers/nearby", Handle)
               .WithName("GetNearbyCustomers")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Lista los clientes activos más cercanos recibiendo las coordenadas en el cuerpo (body) de la petición.")
               .Produces<PagedResult<NearbyCustomerDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromBody] GetNearbyCustomersRequest request,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Validar que el cuerpo de la petición no llegue nulo
            if (request == null)
            {
                return Results.BadRequest(new { Message = "El cuerpo de la petición JSON no puede estar vacío." });
            }

            // 2. Validar que la latitud y la longitud no sean nulas o vacías
            if (!request.Latitude.HasValue)
            {
                return Results.BadRequest(new { Message = "El campo 'latitude' es requerido y no puede ser nulo o estar vacío." });
            }

            if (!request.Longitude.HasValue)
            {
                return Results.BadRequest(new { Message = "El campo 'longitude' es requerido y no puede ser nulo o estar vacío." });
            }

            // 3. Validar paginación correcta
            if (request.Page.HasValue && request.Page.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El número de página ('page') debe ser un número entero mayor a cero." });
            }

            if (request.PageSize.HasValue && request.PageSize.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El tamaño de página ('pageSize') debe ser un número entero mayor a cero." });
            }

            // 4. Extraer tenant_id desde el JWT del usuario logueado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(
                    new { Message = "No se pudo identificar la empresa del colector/administrador autenticado." },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // 5. Extraer collector_id si está presente en las credenciales del colector
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            Guid? collectorId = null;
            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedId))
            {
                collectorId = parsedId;
            }

            // Establecer valores por defecto seguros para paginación si se omiten
            int pageNumber = request.Page ?? 1;
            int size = request.PageSize ?? 10;

            // 6. Enviar consulta a MediatR con los datos limpios y validados
            var query = new GetNearbyCustomersQuery(
                TenantId: tenantId,
                CurrentCollectorId: collectorId,
                Latitude: request.Latitude.Value,
                Longitude: request.Longitude.Value,
                RadiusInMeters: request.RadiusInMeters,
                Page: pageNumber,
                PageSize: size
            );

            var result = await mediator.Send(query, ct);
            return Results.Ok(result);
        }
    }
}
