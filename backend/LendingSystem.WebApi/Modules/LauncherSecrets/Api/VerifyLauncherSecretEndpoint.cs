using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.VerifyLauncherSecret;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.LauncherSecrets.Api
{
    public sealed class VerifyLauncherSecretEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/auth/verify-launcher-code", Handle)
               .WithName("VerifyLauncherCode")
               .WithTags("LauncherSecrets")
               .AllowAnonymous() // Es consumido por la APK con su credencial, no requiere JWT del admin
               .Produces<VerifyLauncherSecretResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized);
        }

        private static async Task<IResult> Handle(
            [FromBody] VerifyLauncherSecretRequest request,
            IMediator mediator,
            CancellationToken ct)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Credential))
            {
                return Results.BadRequest(new { Message = "La credencial de la APK es requerida." });
            }

            if (string.IsNullOrWhiteSpace(request.LauncherCode))
            {
                return Results.BadRequest(new { Message = "El código secreto es requerido." });
            }

            var command = new VerifyLauncherSecretCommand(request.Credential, request.LauncherCode);
            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.Unauthorized => Results.Json(new { Message = result.ErrorMessage }, statusCode: StatusCodes.Status401Unauthorized),
                _ => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }

        private sealed record VerifyLauncherSecretRequest(
            string Credential,
            string LauncherCode
        );
    }
}
