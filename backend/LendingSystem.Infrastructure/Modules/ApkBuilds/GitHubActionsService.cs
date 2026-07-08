using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LendingSystem.Infrastructure.Modules.ApkBuilds
{
    public sealed class GitHubActionsService : IGitHubActionsService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<GitHubActionsService> _logger;

        public GitHubActionsService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<GitHubActionsService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> TriggerWorkflowAsync(
            string collectorId,
            string credential,
            string apiUrl,
            string appVersion,
            string buildNumber,
            CancellationToken ct)
        {
            var token = _configuration["GITHUB_TOKEN"];
            var owner = _configuration["GITHUB_OWNER"];
            var repo = _configuration["GITHUB_REPO"];
            var branch = _configuration["GITHUB_BRANCH"];

            if (string.IsNullOrWhiteSpace(token) || 
                string.IsNullOrWhiteSpace(owner) || 
                string.IsNullOrWhiteSpace(repo) || 
                string.IsNullOrWhiteSpace(branch))
            {
                _logger.LogError("Configuración de GitHub incompleta. Las variables GITHUB_TOKEN, GITHUB_OWNER, GITHUB_REPO y GITHUB_BRANCH son requeridas y no deben estar vacías.");
                return false;
            }

            var requestUri = $"https://api.github.com/repos/{owner}/{repo}/actions/workflows/build-apk.yml/dispatches";

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
            request.Headers.UserAgent.Add(new ProductInfoHeaderValue("LendingSystem-Backend", "1.0"));
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Add("X-GitHub-Api-Version", "2022-11-28");

            var payload = new
            {
                @ref = branch,
                inputs = new
                {
                    collectorId,
                    credential,
                    apiUrl,
                    appVersion,
                    buildNumber
                }
            };

            var json = JsonSerializer.Serialize(payload);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                _logger.LogInformation("Disparando pipeline de compilación en GitHub Actions: {Uri}", requestUri);
                using var response = await _httpClient.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Pipeline de GitHub Actions disparado exitosamente (204 No Content).");
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Fallo al disparar pipeline en GitHub Actions. Código HTTP: {Status}. Error: {Error}", response.StatusCode, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió una excepción al conectar con el API de GitHub Actions.");
                return false;
            }
        }
    }
}
