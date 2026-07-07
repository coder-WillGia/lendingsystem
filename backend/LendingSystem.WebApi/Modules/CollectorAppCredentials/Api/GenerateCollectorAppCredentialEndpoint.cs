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
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.GenerateCollectorAppCredential;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CollectorAppCredentials.Api
{
    public sealed class GenerateCollectorAppCredentialEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/collectors/{collectorId}/app-credentials", Handle)
               .WithName("GenerateCollectorAppCredential")
               .WithTags("CollectorAppCredentials")
               .RequirePermission("collectors.credentials.generate")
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

        private sealed record GenerateRequest(
            string? RotationReason
        );
    }
}
