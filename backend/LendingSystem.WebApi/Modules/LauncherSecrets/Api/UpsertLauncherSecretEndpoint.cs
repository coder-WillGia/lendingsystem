using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.UpsertLauncherSecret;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.LauncherSecrets.Api
{
    public sealed class UpsertLauncherSecretEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/launcher-secret", Handle)
               .WithName("UpsertLauncherSecret")
               .WithTags("LauncherSecrets")
               .RequirePermission("tenant.launcher.secret.manage")
               .Produces<UpsertLauncherSecretResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromBody] UpsertLauncherSecretRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (request == null || string.IsNullOrWhiteSpace(request.LauncherCode))
            {
                return Results.BadRequest(new { Message = "El código secreto del Launcher es requerido." });
            }

            var command = new UpsertLauncherSecretCommand(tenantId, request.LauncherCode);
            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.ValidationError => Results.BadRequest(new { Message = result.ErrorMessage }),
                _ => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }

        private sealed record UpsertLauncherSecretRequest(
            string LauncherCode
        );
    }
}
