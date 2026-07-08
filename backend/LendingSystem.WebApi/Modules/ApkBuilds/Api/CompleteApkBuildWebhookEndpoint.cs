using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.CompleteApkBuild;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LendingSystem.WebApi.Modules.ApkBuilds.Api
{
    public sealed class CompleteApkBuildWebhookEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/webhook/apk-build-completed", Handle)
               .WithName("CompleteApkBuildWebhook")
               .WithTags("ApkBuilds")
               .AllowAnonymous();
        }

        /// <summary>
        /// Procesa el webhook de finalización de compilación de la APK enviado por GitHub Actions.
        /// NOTA: GitHub Actions debe enviar el header de seguridad:
        /// X-Webhook-Secret: &lt;valor_del_secret&gt;
        /// El secreto correspondiente debe configurarse en appsettings.json o variable de entorno bajo 'Security:ApkBuildWebhookSecret'.
        /// </summary>
        private static async Task<IResult> Handle(
            HttpContext httpContext,
            [FromBody] CompleteApkBuildRequest request,
            [FromServices] IMediator mediator,
            [FromServices] IConfiguration configuration,
            [FromServices] ILogger<CompleteApkBuildWebhookEndpoint> logger,
            CancellationToken ct)
        {
            // 1. Extraer y validar el header X-Webhook-Secret
            if (!httpContext.Request.Headers.TryGetValue("X-Webhook-Secret", out var receivedSecretValues) ||
                string.IsNullOrWhiteSpace(receivedSecretValues.ToString()))
            {
                logger.LogWarning("Webhook de compilación APK rechazado: Petición sin cabecera X-Webhook-Secret.");
                return Results.Unauthorized();
            }

            var receivedSecret = receivedSecretValues.ToString();
            var expectedSecret = configuration["Security:ApkBuildWebhookSecret"] 
                                 ?? Environment.GetEnvironmentVariable("APK_BUILD_WEBHOOK_SECRET");

            if (string.IsNullOrWhiteSpace(expectedSecret) || receivedSecret != expectedSecret)
            {
                logger.LogWarning("Webhook de compilación APK rechazado: Secreto de cabecera inválido.");
                return Results.Unauthorized();
            }

            logger.LogInformation("Webhook de compilación APK aceptado: Autenticación de secreto exitosa.");

            // 2. Continuar con el flujo de negocio actual
            if (request == null || string.IsNullOrWhiteSpace(request.CollectorId) || !Guid.TryParse(request.CollectorId, out var collectorId) ||
                string.IsNullOrWhiteSpace(request.SecureUrl) || string.IsNullOrWhiteSpace(request.PublicId))
            {
                logger.LogWarning("Webhook de compilación APK rechazado: Datos de callback inválidos o nulos.");
                return Results.BadRequest(new { Message = "Datos de callback inválidos." });
            }

            var command = new CompleteApkBuildCommand(
                collectorId,
                request.SecureUrl,
                request.PublicId,
                request.Status
            );

            var result = await mediator.Send(command, ct);

            if (!result.IsSuccess)
            {
                logger.LogWarning("Webhook de compilación APK rechazado: No se encontró compilación pendiente o activa para el cobrador {CollectorId}.", collectorId);
                return Results.NotFound(new { Message = result.ErrorMessage });
            }

            logger.LogInformation("Webhook de compilación APK procesado exitosamente: Compilación del cobrador {CollectorId} completada.", collectorId);
            return Results.Ok(new { Message = "Compilación procesada exitosamente por el backend." });
        }

        private sealed record CompleteApkBuildRequest(
            string CollectorId,
            string SecureUrl,
            string PublicId,
            string Status
        );
    }
}
