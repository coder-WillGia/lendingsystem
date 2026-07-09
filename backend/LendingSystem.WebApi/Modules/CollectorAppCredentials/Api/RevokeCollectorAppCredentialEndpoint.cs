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
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RevokeCollectorAppCredential;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CollectorAppCredentials.Api
{
    /// <summary>
    /// Endpoint administrativo para revocar (bloquear) el acceso de un dispositivo móvil emparejado a un cobrador.
    /// </summary>
    public sealed class RevokeCollectorAppCredentialEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/collectors/{collectorId}/app-credentials/revoke", Handle)
               .WithName("RevokeCollectorAppCredential")
               .WithTags("CollectorAppCredentials")
               .RequirePermission("collectors.credentials.revoke")
               .WithSummary("Bloquea/Revoca de forma inmediata la credencial activa del cobrador, impidiendo que el dispositivo móvil inicie sesión.")
               .Produces<RevokeCollectorAppCredentialResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            Guid collectorId,
            [FromBody] RevokeRequest? request,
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

            // 2. Extraer user_id del creador desde claims
            var creatorClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? claimsPrincipal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(creatorClaim) || !Guid.TryParse(creatorClaim, out var creatorUserId))
            {
                return Results.Unauthorized();
            }

            var command = new RevokeCollectorAppCredentialCommand(tenantId, collectorId, request?.RotationReason)
            {
                // Inyectamos el usuario que revoca la credencial
                CreatedByUserId = creatorUserId
            };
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
        /// Payload para revocar la credencial activa de un cobrador.
        /// </summary>
        private sealed record RevokeRequest(
            /// <summary>
            /// [Opcional] Razón o motivo del bloqueo de credenciales (ej: "Pérdida de celular", "Despido del cobrador").
            /// Si se omite, el sistema asignará por defecto: "ManualRotation".
            /// </summary>
            [Description("[Opcional] Motivo del bloqueo o revocación de credenciales.")]
            string? RotationReason
        );
    }
}
