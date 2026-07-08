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

        private static async Task<IResult> Handle(
            [FromBody] CompleteApkBuildRequest request,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CollectorId) || !Guid.TryParse(request.CollectorId, out var collectorId) ||
                string.IsNullOrWhiteSpace(request.SecureUrl) || string.IsNullOrWhiteSpace(request.PublicId))
            {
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
                return Results.NotFound(new { Message = result.ErrorMessage });
            }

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
