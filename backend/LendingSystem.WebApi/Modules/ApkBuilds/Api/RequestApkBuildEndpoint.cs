using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.RequestApkBuild;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
namespace LendingSystem.WebApi.Modules.ApkBuilds.Api
{
    public sealed class RequestApkBuildEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/collectors/{collectorId:guid}/build-apk", Handle)
               .WithName("RequestApkBuild")
               .WithTags("ApkBuilds")
               .RequirePermission("collectors.manage");
        }


        private static async Task<IResult> Handle(
            Guid collectorId,
            ClaimsPrincipal user,
            [FromQuery] bool? force,
            [FromServices] IMediator mediator,
            [FromServices] IConfiguration configuration,
            CancellationToken ct)
        {
            var tenantIdClaim = user.FindFirst("tenant_id")?.Value;
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId) ||
                string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            // Obtener el backend url configurado para pasarlo a Flutter
            var backendUrl = configuration["BACKEND_URL"];

            if (string.IsNullOrWhiteSpace(backendUrl))
            {
                return Results.BadRequest(new { Message = "La variable de entorno 'BACKEND_URL' no está configurada en el servidor." });
            }

            var command = new RequestApkBuildCommand(tenantId, collectorId, userId, backendUrl, force ?? false);
            var result = await mediator.Send(command, ct);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ResultErrorType.NotFound => Results.NotFound(new { Message = result.ErrorMessage }),
                    ResultErrorType.Unauthorized => Results.Forbid(),
                    ResultErrorType.Conflict => (result.ErrorMessage?.StartsWith("REQUIRES_CONFIRMATION|") == true)
                        ? Results.Json(new { RequiresConfirmation = true, Message = result.ErrorMessage.Substring("REQUIRES_CONFIRMATION|".Length) }, statusCode: StatusCodes.Status409Conflict)
                        : Results.Conflict(new { Message = result.ErrorMessage }),
                    _ => Results.BadRequest(new { Message = result.ErrorMessage })
                };
            }

            var downloadLink = $"/api/v1/tenant/collectors/download-apk/{result.Value!.BuildId}";
            
            return Results.Ok(new
            {
                result.Value.BuildId,
                result.Value.Status,
                result.Value.Message,
                DownloadLink = downloadLink
            });
        }
    }
}
