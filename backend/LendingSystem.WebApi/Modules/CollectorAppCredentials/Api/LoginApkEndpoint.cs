using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CollectorAppCredentials.Api
{
    public sealed class LoginApkEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            // Nota: Este endpoint es público ya que sirve para iniciar sesión desde la APK
            app.MapPost("/api/v1/auth/login-apk", Handle)
               .WithName("LoginApk")
               .WithTags("Auth")
               .AllowAnonymous()
               .Produces<LoginApkResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized);
        }

        private static async Task<IResult> Handle(
            [FromBody] LoginApkRequest request,
            IMediator mediator,
            CancellationToken ct)
        {
            var command = new LoginApkCommand(
                request.Credential,
                request.DeviceId,
                request.DeviceName
            );

            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.ValidationError => Results.BadRequest(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized    => Results.Json(new { Message = result.ErrorMessage }, statusCode: StatusCodes.Status401Unauthorized),
                _                               => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }

        private sealed record LoginApkRequest(
            string Credential,
            string? DeviceId,
            string? DeviceName
        );
    }
}
