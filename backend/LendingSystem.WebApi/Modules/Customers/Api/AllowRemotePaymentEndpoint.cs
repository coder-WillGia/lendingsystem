using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.AllowRemotePayment;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed class AllowRemotePaymentEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            // Registrar endpoint POST para habilitar el permiso de cobro remoto de una ruta activa
            app.MapPost("/api/v1/tenant/customers/{id}/allow-remote", Handle)
               .WithName("AllowRemotePayment")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Concede un permiso especial de un solo uso para omitir la validación de 100m y cobrar fuera del rango domiciliario, extendiendo también la ruta por 15 minutos.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status409Conflict)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromRoute] Guid id,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Validar identificador del cliente de la ruta
            if (id == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El identificador del cliente ('id') no puede estar vacío." });
            }

            // 2. Extraer tenant_id desde el token JWT
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa del colector autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 3. Extraer collector_id desde el token JWT
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            if (string.IsNullOrEmpty(collectorClaim) || !Guid.TryParse(collectorClaim, out var collectorId))
            {
                return Results.BadRequest(new { Message = "Solo los cobradores con cuentas de colector asignadas pueden solicitar la exención de cobro remoto." });
            }

            // 4. Enviar el comando a MediatR
            var command = new AllowRemotePaymentCommand(
                TenantId: tenantId,
                CustomerId: id,
                CollectorId: collectorId
            );

            var result = await mediator.Send(command, ct);
            if (!result.IsSuccess)
            {
                if (result.ErrorType == ResultErrorType.NotFound)
                {
                    return Results.NotFound(new { Message = result.ErrorMessage });
                }
                if (result.ErrorType == ResultErrorType.Conflict)
                {
                    return Results.Conflict(new { Message = result.ErrorMessage });
                }
                return Results.BadRequest(new { Message = result.ErrorMessage });
            }

            return Results.Ok(new { Message = "Permiso de cobro remoto concedido con éxito. El temporizador de tu ruta ha sido extendido por 15 minutos adicionales." });
        }
    }
}
