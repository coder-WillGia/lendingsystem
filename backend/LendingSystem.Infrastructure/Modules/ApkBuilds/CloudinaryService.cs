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
    public sealed class CloudinaryService : ICloudinaryService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CloudinaryService> _logger;

        public CloudinaryService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<CloudinaryService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> DestroyRawResourceAsync(string publicId, CancellationToken ct)
        {
            // Credenciales de Cloudinary
            var cloudName = _configuration["CLOUDINARY_CLOUD_NAME"];
            var apiKey = _configuration["CLOUDINARY_API_KEY"];
            var apiSecret = _configuration["CLOUDINARY_API_SECRET"];

            if (string.IsNullOrWhiteSpace(cloudName) || string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(apiSecret))
            {
                _logger.LogError("Las credenciales de Cloudinary no están completamente configuradas.");
                return false;
            }

            // Cloudinary Admin API DELETE URI (ahora para tipo video)
            var requestUri = $"https://api.cloudinary.com/v1_1/{cloudName}/resources/video/upload?public_ids[]={Uri.EscapeDataString(publicId)}";

            using var request = new HttpRequestMessage(HttpMethod.Delete, requestUri);
            
            // Generar header Basic Auth
            var authBytes = Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}");
            var base64Auth = Convert.ToBase64String(authBytes);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", base64Auth);

            try
            {
                _logger.LogInformation("Llamando a Cloudinary para eliminar físicamente el recurso de tipo video: {PublicId}", publicId);
                using var response = await _httpClient.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Recurso video '{PublicId}' eliminado exitosamente de Cloudinary.", publicId);
                    return true;
                }


                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Fallo al eliminar recurso en Cloudinary. Status: {Status}. Detalle: {Error}", response.StatusCode, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió una excepción al conectar con la API de Cloudinary para destrucción.");
                return false;
            }
        }
    }
}
