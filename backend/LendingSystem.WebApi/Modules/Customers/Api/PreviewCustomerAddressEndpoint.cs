using System.Globalization;
using System.Security.Claims;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.PreviewCustomerAddress;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    /// <summary>
    /// Endpoint HTTP para previsualizar la dirección aproximada de una ubicación elegida en el mapa.
    ///
    /// Flujo esperado desde frontend:
    /// 1. El usuario mueve el pin o hace clic en el mapa.
    /// 2. El frontend envía las coordenadas al backend por query string.
    /// 3. El backend valida autenticación, permiso RBAC y formato básico de las coordenadas.
    /// 4. El caso de uso consulta el servicio de reverse geocoding.
    /// 5. Se devuelve una dirección textual lista para mostrar al usuario.
    ///
    /// Ejemplo de llamada válida:
    /// GET /api/v1/tenant/customers/address-preview?latitude=-12.0943&amp;longitude=-77.0371
    ///
    /// Reglas de entrada:
    /// - latitude es obligatorio
    /// - longitude es obligatorio
    /// - ambos deben venir en formato decimal usando punto
    /// - no se aceptan valores vacíos, nulos, NaN o Infinity
    ///
    /// Ejemplos de error controlado:
    /// - Falta latitude -> 400 BadRequest con mensaje claro
    /// - longitude vacía -> 400 BadRequest con mensaje claro
    /// - coordenada malformada -> 400 BadRequest con mensaje claro
    /// - coordenada fuera de rango -> 400 BadRequest desde el caso de uso
    ///
    /// Permiso requerido:
    /// - customers.read
    ///
    /// Este permiso cubre tanto al rol Admin como al rol Collector según la matriz RBAC actual,
    /// por lo que ambos perfiles pueden consultar el mapa y ver la dirección resuelta.
    /// </summary>
    public sealed class PreviewCustomerAddressEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/customers/address-preview", Handle)
               .WithName("PreviewCustomerAddress")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Resuelve una dirección aproximada a partir de coordenadas para previsualización en el frontend.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromQuery] string? latitude,
            [FromQuery] string? longitude,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Validar que el usuario autenticado pertenezca a un tenant válido.
            //    Aunque este endpoint no modifica datos, sí forma parte del flujo protegido
            //    de clientes y no debe quedar expuesto sin contexto de empresa.
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrWhiteSpace(tenantClaim) || !Guid.TryParse(tenantClaim, out _))
            {
                return Results.Json(
                    new { Message = "No se pudo identificar la empresa del usuario autenticado." },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Validar presencia de parámetros obligatorios.
            //    Aquí detenemos requests incompletos antes de llegar al caso de uso.
            if (string.IsNullOrWhiteSpace(latitude))
            {
                return Results.BadRequest(new
                {
                    Message = "Debes enviar una latitud válida en el parámetro 'latitude'.",
                    Field = "latitude"
                });
            }

            if (string.IsNullOrWhiteSpace(longitude))
            {
                return Results.BadRequest(new
                {
                    Message = "Debes enviar una longitud válida en el parámetro 'longitude'.",
                    Field = "longitude"
                });
            }

            // 3. Validar formato decimal usando CultureInfo.InvariantCulture para evitar
            //    inconsistencias regionales entre frontend, móviles y clientes externos.
            if (!double.TryParse(latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLatitude) ||
                double.IsNaN(parsedLatitude) ||
                double.IsInfinity(parsedLatitude))
            {
                return Results.BadRequest(new
                {
                    Message = "El valor enviado en 'latitude' no tiene un formato decimal válido. Usa grados decimales con punto, por ejemplo: -12.0943.",
                    Field = "latitude",
                    ReceivedValue = latitude
                });
            }

            if (!double.TryParse(longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLongitude) ||
                double.IsNaN(parsedLongitude) ||
                double.IsInfinity(parsedLongitude))
            {
                return Results.BadRequest(new
                {
                    Message = "El valor enviado en 'longitude' no tiene un formato decimal válido. Usa grados decimales con punto, por ejemplo: -77.0371.",
                    Field = "longitude",
                    ReceivedValue = longitude
                });
            }

            // 4. Enviar la consulta a la capa Application/Core.
            //    El endpoint no resuelve direcciones por sí mismo; solo adapta HTTP hacia el caso de uso.
            var query = new PreviewCustomerAddressQuery(parsedLatitude, parsedLongitude);
            var result = await mediator.Send(query, ct);

            if (result.IsSuccess)
            {
                // Respuesta exitosa esperada por frontend:
                // {
                //   "address": "460, Avenida Jorge Basadre Grohmann, El Rosario, San Isidro, Lima, Perú",
                //   "latitude": -12.0943,
                //   "longitude": -77.0371
                // }
                return Results.Ok(result.Value);
            }

            // 5. Traducir el resultado del caso de uso a códigos HTTP claros para frontend y backend.
            //    - 400 cuando las coordenadas son inválidas o no se pudo resolver una dirección útil.
            //    - 401 solo si el caso de uso llegara a marcar un flujo no autorizado.
            return result.ErrorType switch
            {
                ResultErrorType.ValidationError => Results.BadRequest(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized => Results.Unauthorized(),
                _ => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }
    }
}
