using System;
using System.ComponentModel;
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
    /// <summary>
    /// Endpoint público de autenticación silenciosa para el dispositivo de la App Flutter del cobrador.
    /// </summary>
    public sealed class LoginApkEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/auth/login-apk", Handle)
               .WithName("LoginApk")
               .WithTags("Auth")
               .AllowAnonymous()
               .WithSummary("Autentica de forma silenciosa el dispositivo móvil del cobrador a través de su firma digital criptográfica.")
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

        /// <summary>
        /// Datos requeridos por el dispositivo móvil para iniciar sesión de forma silenciosa.
        /// </summary>
        private sealed record LoginApkRequest(
            /// <summary>Firma o token criptográfico en texto plano (comienza con 'LSC_live_').</summary>
            [Description("Firma digital criptográfica en texto plano. Ej: LSC_live_xxx")]
            string Credential,

            /// <summary>Identificador único de la instalación física de la app en el dispositivo (UUID).</summary>
            [Description("UUID de instalación de la app en el dispositivo.")]
            string InstallationId,

            /// <summary>[Opcional] Nombre legible del dispositivo (ej: 'Xiaomi Redmi Note 10').</summary>
            [Description("[Opcional] Nombre del dispositivo.")]
            string? DeviceName,

            /// <summary>[Opcional] Modelo de hardware del dispositivo (ej: 'M2101K7AG').</summary>
            [Description("[Opcional] Modelo de hardware.")]
            string? DeviceModel,

            /// <summary>Plataforma del sistema operativo del dispositivo. Valores: Android = 0, iOS = 1.</summary>
            [Description("Plataforma. 0 = Android, 1 = iOS.")]
            AppPlatform? Platform,

            /// <summary>[Opcional] Versión semántica de la app instalada (ej: '1.0.0').</summary>
            [Description("[Opcional] Versión semántica de la app. Ej: 1.0.0")]
            string? AppVersion,

            /// <summary>[Opcional] Número secuencial de compilación (ej: 45).</summary>
            [Description("[Opcional] Número secuencial de build.")]
            int? AppBuildNumber
        );
    }
}
