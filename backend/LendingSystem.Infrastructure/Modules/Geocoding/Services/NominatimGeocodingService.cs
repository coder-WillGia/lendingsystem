using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.RateLimiting;
using LendingSystem.Core.Modules.Geocoding.Domain.Models;
using LendingSystem.Core.Modules.Geocoding.Domain.Repositories;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace LendingSystem.Infrastructure.Modules.Geocoding.Services
{
    public sealed class NominatimGeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConnectionMultiplexer _redisConnection;
        private readonly ILogger<NominatimGeocodingService> _logger;

        // Rate Limiter: Máximo 1 token, reposición de 1 token cada 1 segundo.
        private static readonly TokenBucketRateLimiter _rateLimiter = new(new TokenBucketRateLimiterOptions
        {
            TokenLimit = 1,
            QueueLimit = 10,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            TokensPerPeriod = 1,
            AutoReplenishment = true
        });

        public NominatimGeocodingService(
            HttpClient httpClient,
            IConnectionMultiplexer redisConnection,
            ILogger<NominatimGeocodingService> logger)
        {
            _httpClient = httpClient;
            _redisConnection = redisConnection;
            _logger = logger;
        }

        public async Task<GeocodingResult?> SearchAddressAsync(string address, CancellationToken cancellationToken)
        {
            var cacheKey = $"geo:{address.ToLowerInvariant()}";

            // 1. Intentar buscar en Redis con manejo de errores robusto (si no está disponible localmente)
            try
            {
                if (_redisConnection.IsConnected)
                {
                    var db = _redisConnection.GetDatabase();
                    var cachedVal = await db.StringGetAsync(cacheKey);
                    if (cachedVal.HasValue)
                    {
                        _logger.LogInformation("Redis Caché HIT para '{Address}'", address);
                        return JsonSerializer.Deserialize<GeocodingResult>(cachedVal.ToString());
                    }
                }
                else
                {
                    _logger.LogWarning("Redis no está conectado. Omitiendo lectura de caché para '{Address}'", address);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al consultar la caché de Redis para '{Address}'", address);
            }

            // 2. Control de Tasa (Rate Limiting) para respetar las políticas de uso de Nominatim
            using var lease = await _rateLimiter.AcquireAsync(1, cancellationToken);
            if (!lease.IsAcquired)
            {
                _logger.LogWarning("La solicitud de geocodificación fue rechazada por el limitador de tasa local.");
                return null;
            }

            // 3. Consultar la API de Nominatim
            try
            {
                var escapedAddress = Uri.EscapeDataString(address);
                var url = $"/search?q={escapedAddress}&format=jsonv2&limit=1";

                _logger.LogInformation("Consultando Nominatim API para '{Address}'", address);
                var response = await _httpClient.GetAsync(url, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Nominatim API retornó código de estado HTTP erróneo {StatusCode}.", response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                using var jsonDoc = JsonDocument.Parse(content);
                var array = jsonDoc.RootElement;

                if (array.ValueKind != JsonValueKind.Array || array.GetArrayLength() == 0)
                {
                    _logger.LogWarning("Nominatim no encontró coordenadas para '{Address}'", address);
                    return null;
                }

                var firstResult = array[0];
                var latStr = firstResult.GetProperty("lat").GetString() ?? "0";
                var lonStr = firstResult.GetProperty("lon").GetString() ?? "0";
                var displayName = firstResult.GetProperty("display_name").GetString() ?? address;

                var latitude = double.Parse(latStr, System.Globalization.CultureInfo.InvariantCulture);
                var longitude = double.Parse(lonStr, System.Globalization.CultureInfo.InvariantCulture);

                var result = new GeocodingResult(latitude, longitude, displayName);

                // 4. Intentar guardar en Redis por 30 días con manejo de errores robusto
                try
                {
                    if (_redisConnection.IsConnected)
                    {
                        var db = _redisConnection.GetDatabase();
                        var serialized = JsonSerializer.Serialize(result);
                        await db.StringSetAsync(cacheKey, serialized, TimeSpan.FromDays(30));
                        _logger.LogInformation("Redis Caché: Guardado '{Address}' por 30 días", address);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error al escribir en la caché de Redis para '{Address}'", address);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción durante la llamada a Nominatim para '{Address}'", address);
                return null;
            }
        }
    }
}
