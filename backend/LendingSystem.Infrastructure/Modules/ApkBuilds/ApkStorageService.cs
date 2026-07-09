using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LendingSystem.Infrastructure.Modules.ApkBuilds
{
    /// <summary>
    /// Adaptador de infraestructura para gestionar la eliminación de recursos de APK en Cloudinary o GitHub Releases.
    /// </summary>
    public sealed class ApkStorageService : IApkStorageService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApkStorageService> _logger;

        public ApkStorageService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<ApkStorageService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> DestroyRawResourceAsync(string publicId, CancellationToken ct)
        {
            var token = _configuration["GITHUB_TOKEN"];
            var owner = _configuration["GITHUB_OWNER"];
            var repo = _configuration["GITHUB_REPO"];

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
            {
                _logger.LogError("Las credenciales de GitHub no están completamente configuradas para la eliminación de releases.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(publicId))
            {
                _logger.LogWarning("Se intentó eliminar una release de GitHub con un publicId vacío o nulo.");
                return false;
            }

            // El publicId almacena directamente el tag de la release en GitHub (ej: build-019f4557-...)
            var tagName = publicId;

            try
            {
                _logger.LogInformation("Eliminando físicamente la Release y Etiqueta en GitHub para el tag: {TagName}", tagName);

                // 1. Obtener la Release por su etiqueta (tag)
                var requestUri = $"https://api.github.com/repos/{owner}/{repo}/releases/tags/{tagName}";
                using var getRequest = new HttpRequestMessage(HttpMethod.Get, requestUri);
                getRequest.Headers.Add("User-Agent", "LendingSystem");
                getRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                getRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

                using var getResponse = await _httpClient.SendAsync(getRequest, ct);
                if (getResponse.IsSuccessStatusCode)
                {
                    var responseBody = await getResponse.Content.ReadAsStringAsync(ct);
                    using var doc = System.Text.Json.JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("id", out var idProp))
                    {
                        var releaseId = idProp.GetInt64();
                        
                        // 2. Eliminar la Release por ID
                        var deleteUri = $"https://api.github.com/repos/{owner}/{repo}/releases/{releaseId}";
                        using var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, deleteUri);
                        deleteRequest.Headers.Add("User-Agent", "LendingSystem");
                        deleteRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        deleteRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
                        
                        using var deleteResponse = await _httpClient.SendAsync(deleteRequest, ct);
                        if (deleteResponse.IsSuccessStatusCode)
                        {
                            _logger.LogInformation("Release ID {ReleaseId} eliminada correctamente de GitHub.", releaseId);
                        }
                    }
                }

                // 3. Eliminar la etiqueta (tag) en Git para no dejar tags huérfanos
                var deleteTagUri = $"https://api.github.com/repos/{owner}/{repo}/git/refs/tags/{tagName}";
                using var deleteTagRequest = new HttpRequestMessage(HttpMethod.Delete, deleteTagUri);
                deleteTagRequest.Headers.Add("User-Agent", "LendingSystem");
                deleteTagRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                deleteTagRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
                
                using var deleteTagResponse = await _httpClient.SendAsync(deleteTagRequest, ct);
                if (deleteTagResponse.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Etiqueta de Git '{TagName}' eliminada correctamente de GitHub.", tagName);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al intentar eliminar la release de GitHub para el tag {TagName}", tagName);
                return false;
            }
        }
    }
}
