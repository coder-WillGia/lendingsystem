using System;
using System.ComponentModel;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.GenerateCollectorAppCredential;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CollectorAppCredentials.Api
{
    /// <summary>
    /// Endpoint administrativo para generar y rotar las credenciales criptográficas de acceso móvil para un cobrador específico.
    /// </summary>
    public sealed class GenerateCollectorAppCredentialEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/collectors/{collectorId}/app-credentials", Handle)
               .WithName("GenerateCollectorAppCredential")
               .WithTags("CollectorAppCredentials")
               .RequirePermission("collectors.credentials.generate")
               .WithSummary("Genera una nueva firma criptográfica de acceso para la aplicación móvil del cobrador. Invalida cualquier credencial previa del mismo cobrador.")
               .Produces<GenerateCollectorAppCredentialResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status404NotFound);
        }

        private static async Task<IResult> Handle(
            Guid collectorId,
            [FromBody] GenerateRequest? request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde claims
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Extraer user_id (creador) desde claims
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? claimsPrincipal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var creatorUserId))
            {
                return Results.Unauthorized();
            }

            var command = new GenerateCollectorAppCredentialCommand(
                tenantId, 
                collectorId, 
                creatorUserId, 
                request?.RotationReason
            );
            
            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.NotFound     => Results.NotFound(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized => Results.Json(new { Message = result.ErrorMessage }, statusCode: StatusCodes.Status403Forbidden),
                _                            => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }

        /// <summary>
        /// Payload para solicitar la generación o rotación de credenciales.
        /// </summary>
        private sealed record GenerateRequest(
            /// <summary>
            /// [Opcional] Razón o motivo de la generación/rotación.
            /// Si es la primera vez, el sistema asignará por defecto: "Configuración inicial del dispositivo".
            /// Si ya tenía credenciales previas, asignará: "Rotación manual por administrador (regeneración de credenciales)".
            /// </summary>
            [Description("[Opcional] Motivo o razón del cambio o rotación de credenciales.")]
            string? RotationReason
        );
    }
}
