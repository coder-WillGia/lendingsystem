using System;
using System.Net.Http;
using System.Net.Http.Headers;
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
using Microsoft.Extensions.Configuration;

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
            [FromServices] IConfiguration configuration,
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

            // 1. Extraer la URL de descarga web de GitHub
            var githubWebUrl = result.Value!;

            // 2. Extraer el tagName desde la URL de GitHub
            // Ejemplo URL: https://github.com/owner/repo/releases/download/build-d53ff9d1-.../app-release-signed.apk
            var releasesSegment = "/releases/download/";
            var startIndex = githubWebUrl.IndexOf(releasesSegment);
            if (startIndex == -1)
            {
                return Results.BadRequest(new { Message = "La URL de descarga no tiene un formato válido." });
            }

            var tagPart = githubWebUrl.Substring(startIndex + releasesSegment.Length);
            var slashIndex = tagPart.IndexOf("/");
            if (slashIndex == -1)
            {
                return Results.BadRequest(new { Message = "El tag del release no pudo ser identificado." });
            }
            var tagName = tagPart.Substring(0, slashIndex);

            // 3. Obtener variables de entorno/configuración
            var token = configuration["GITHUB_TOKEN"] ?? Environment.GetEnvironmentVariable("GITHUB_TOKEN");
            var owner = configuration["GITHUB_OWNER"] ?? Environment.GetEnvironmentVariable("GITHUB_OWNER");
            var repo = configuration["GITHUB_REPO"] ?? Environment.GetEnvironmentVariable("GITHUB_REPO");

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
            {
                return Results.Json(new { Message = "Error de configuración de almacenamiento de APK." }, statusCode: StatusCodes.Status500InternalServerError);
            }

            // 4. Llamar a la API de GitHub para obtener la información de la release por tag y extraer el ID del asset
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "LendingSystem-Backend");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

            var releaseApiUri = $"https://api.github.com/repos/{owner}/{repo}/releases/tags/{tagName}";
            using var getReleaseResponse = await httpClient.GetAsync(releaseApiUri, ct);
            if (!getReleaseResponse.IsSuccessStatusCode)
            {
                return Results.Json(new { Message = "No se pudo obtener la información de descarga desde el repositorio remoto." }, statusCode: (int)getReleaseResponse.StatusCode);
            }

            var responseBody = await getReleaseResponse.Content.ReadAsStringAsync(ct);
            using var doc = System.Text.Json.JsonDocument.Parse(responseBody);
            
            if (!doc.RootElement.TryGetProperty("assets", out var assetsProp) || assetsProp.ValueKind != System.Text.Json.JsonValueKind.Array)
            {
                return Results.BadRequest(new { Message = "No se encontraron archivos en la compilación remota." });
            }

            var firstAsset = System.Linq.Enumerable.FirstOrDefault(assetsProp.EnumerateArray());
            if (firstAsset.ValueKind == System.Text.Json.JsonValueKind.Undefined || !firstAsset.TryGetProperty("id", out var idProp))
            {
                return Results.BadRequest(new { Message = "La compilación no posee un identificador de archivo válido." });
            }

            var assetId = idProp.GetInt64();

            // 5. Hacer la petición al asset con redirección desactivada para obtener la URL temporal firmada de AWS S3 de GitHub
            using var handler = new HttpClientHandler { AllowAutoRedirect = false };
            using var s3Client = new HttpClient(handler);
            
            using var getAssetRequest = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{owner}/{repo}/releases/assets/{assetId}");
            getAssetRequest.Headers.Add("User-Agent", "LendingSystem-Backend");
            getAssetRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            getAssetRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/octet-stream"));

            using var getAssetResponse = await s3Client.SendAsync(getAssetRequest, ct);
            
            if (getAssetResponse.StatusCode == System.Net.HttpStatusCode.Found || getAssetResponse.StatusCode == System.Net.HttpStatusCode.Redirect)
            {
                var s3Url = getAssetResponse.Headers.Location?.ToString();
                if (!string.IsNullOrEmpty(s3Url))
                {
                    // Redirigir al cobrador directamente al enlace temporal firmado de S3 (máxima velocidad, privado)
                    return Results.Redirect(s3Url, permanent: false, preserveMethod: false);
                }
            }

            // Si por alguna razón no hace redirect y devuelve los bytes directamente
            if (getAssetResponse.IsSuccessStatusCode)
            {
                var stream = await getAssetResponse.Content.ReadAsStreamAsync(ct);
                return Results.File(stream, "application/vnd.android.package-archive", "app-release-signed.apk");
            }

            return Results.BadRequest(new { Message = "No se pudo generar el enlace temporal para descargar la APK." });
        }
    }
}
