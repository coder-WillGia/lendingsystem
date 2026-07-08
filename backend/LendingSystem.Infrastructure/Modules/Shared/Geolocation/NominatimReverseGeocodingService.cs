using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using Microsoft.Extensions.Logging;

namespace LendingSystem.Infrastructure.Modules.Shared.Geolocation
{
    public sealed class NominatimReverseGeocodingService : IReverseGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<NominatimReverseGeocodingService> _logger;

        public NominatimReverseGeocodingService(
            HttpClient httpClient,
            ILogger<NominatimReverseGeocodingService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> GetAddressFromCoordinatesAsync(double latitude, double longitude, CancellationToken cancellationToken)
        {
            try
            {
                var latStr = latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                var lonStr = longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);

                var url = $"/reverse?format=jsonv2&lat={latStr}&lon={lonStr}";

                var response = await _httpClient.GetAsync(url, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("El servicio de Reverse Geocoding retornó error HTTP {StatusCode}.", response.StatusCode);
                    return "Dirección no disponible";
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                using var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                // 1. Intentar obtener display_name
                if (root.TryGetProperty("display_name", out var displayNameProp))
                {
                    var displayName = displayNameProp.GetString();
                    if (!string.IsNullOrWhiteSpace(displayName))
                    {
                        return displayName;
                    }
                }

                // 2. Si no existe, intentar construirlo desde address
                if (root.TryGetProperty("address", out var addressProp))
                {
                    string? road = addressProp.TryGetProperty("road", out var r) ? r.GetString() : null;
                    string? houseNumber = addressProp.TryGetProperty("house_number", out var hn) ? hn.GetString() : null;
                    string? suburb = addressProp.TryGetProperty("suburb", out var s) ? s.GetString() : null;
                    string? district = addressProp.TryGetProperty("district", out var d) ? d.GetString() : null;
                    string? city = addressProp.TryGetProperty("city", out var c) ? c.GetString() : null;
                    string? state = addressProp.TryGetProperty("state", out var st) ? st.GetString() : null;
                    string? country = addressProp.TryGetProperty("country", out var co) ? co.GetString() : null;

                    var parts = new System.Collections.Generic.List<string>();

                    if (!string.IsNullOrWhiteSpace(road))
                    {
                        parts.Add(string.IsNullOrWhiteSpace(houseNumber) ? road : $"{road} {houseNumber}");
                    }
                    if (!string.IsNullOrWhiteSpace(suburb)) parts.Add(suburb);
                    if (!string.IsNullOrWhiteSpace(district)) parts.Add(district);
                    if (!string.IsNullOrWhiteSpace(city)) parts.Add(city);
                    if (!string.IsNullOrWhiteSpace(state)) parts.Add(state);
                    if (!string.IsNullOrWhiteSpace(country)) parts.Add(country);

                    if (parts.Count > 0)
                    {
                        return string.Join(", ", parts);
                    }
                }

                return "Dirección no disponible";
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Excepción durante la llamada a Reverse Geocoding para las coordenadas ({Latitude}, {Longitude}).", latitude, longitude);
                return "Dirección no disponible";
            }
        }
    }
}
