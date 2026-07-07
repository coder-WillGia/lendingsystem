using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.GetLauncherSecret;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.LauncherSecrets.Api
{
    public sealed class GetLauncherSecretEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/launcher-secret", Handle)
               .WithName("GetLauncherSecret")
               .WithTags("LauncherSecrets")
               .RequirePermission("tenant.launcher.secret.manage")
               .Produces<GetLauncherSecretResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status404NotFound);
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var query = new GetLauncherSecretQuery(tenantId);
            var result = await mediator.Send(query, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.NotFound => Results.NotFound(new { Message = result.ErrorMessage }),
                _ => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }
    }
}
