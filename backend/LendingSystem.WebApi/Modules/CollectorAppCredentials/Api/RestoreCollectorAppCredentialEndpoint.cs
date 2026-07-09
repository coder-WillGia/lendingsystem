using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RestoreCollectorAppCredential;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CollectorAppCredentials.Api
{
    /// <summary>
    /// Endpoint administrativo para restaurar el acceso de un dispositivo móvil previamente bloqueado (revocado).
    /// </summary>
    public sealed class RestoreCollectorAppCredentialEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/collectors/{collectorId}/app-credentials/restore", Handle)
               .WithName("RestoreCollectorAppCredential")
               .WithTags("CollectorAppCredentials")
               .RequirePermission("collectors.credentials.restore")
               .WithSummary("Desbloquea y restaura el acceso al dispositivo móvil del cobrador previamente revocado, sin necesidad de compilar un nuevo APK.")
               .Produces<RestoreCollectorAppCredentialResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            Guid collectorId,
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

            var command = new RestoreCollectorAppCredentialCommand(tenantId, collectorId)
            {
                RestoredByUserId = creatorUserId
            };
            
            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.NotFound        => Results.NotFound(new { Message = result.ErrorMessage }),
                ResultErrorType.ValidationError => Results.BadRequest(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized    => Results.Json(new { Message = result.ErrorMessage }, statusCode: StatusCodes.Status403Forbidden),
                _                               => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }
    }
}
