using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkDownloadUrl;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.ApkBuilds.Api
{
    public sealed class DownloadApkEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/collectors/download-apk/{buildId:guid}", Handle)
               .WithName("DownloadApk")
               .WithTags("ApkBuilds")
               .AllowAnonymous();
        }

        private static async Task<IResult> Handle(
            Guid buildId,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            var query = new GetApkDownloadUrlQuery(buildId);
            var result = await mediator.Send(query, ct);

            if (!result.IsSuccess)
            {
                if (result.ErrorType == ResultErrorType.NotFound)
                {
                    return Results.NotFound(new { Message = result.ErrorMessage });
                }

                if (result.ErrorType == ResultErrorType.Conflict)
                {
                    return Results.Json(new { Error = result.ErrorMessage }, statusCode: StatusCodes.Status410Gone);
                }

                return Results.BadRequest(new { Message = result.ErrorMessage });
            }

            // Redirigir temporalmente (302 Redirect) al binario en Cloudinary
            return Results.Redirect(result.Value!, permanent: false, preserveMethod: false);
        }
    }
}
