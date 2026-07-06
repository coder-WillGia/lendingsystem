using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk;
using LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CollectorAppCredentials.Api
{
    public sealed class LoginApkEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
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
            FluentValidation.IValidator<LoginApkCommand> validator,
            CancellationToken ct)
        {
            // Validar que el InstallationId sea un Guid/UUID válido
            if (string.IsNullOrWhiteSpace(request.InstallationId) || !Guid.TryParse(request.InstallationId, out var parsedInstallationId))
            {
                return Results.BadRequest(new { Message = "El identificador de instalación (InstallationId) no tiene un formato UUID/GUID válido." });
            }

            var command = new LoginApkCommand(
                request.Credential ?? string.Empty,
                parsedInstallationId,
                request.DeviceName ?? string.Empty,
                request.DeviceModel ?? string.Empty,
                request.Platform,
                request.AppVersion ?? string.Empty,
                request.AppBuildNumber
            );

            // Validar campos obligatorios de la APK
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            if (!string.IsNullOrEmpty(result.ErrorCode))
            {
                return Results.Json(new { Code = result.ErrorCode, Message = result.ErrorMessage }, statusCode: StatusCodes.Status401Unauthorized);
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
            string InstallationId,
            string? DeviceName,
            string? DeviceModel,
            AppPlatform? Platform,
            string? AppVersion,
            int? AppBuildNumber
        );
    }
}
