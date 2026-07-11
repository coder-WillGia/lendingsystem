using System;
using LendingSystem.Core.Modules.Geocoding.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.Geocoding.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace LendingSystem.Infrastructure.Modules.Geocoding
{
    public static class GeocodingModuleConfiguration
    {
        public static IServiceCollection AddGeocodingModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrar ConnectionMultiplexer de Redis con AbortOnConnectFail = false para que no rompa el startup
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var redisUrl = configuration.GetConnectionString("Redis");
                if (string.IsNullOrEmpty(redisUrl))
                {
                    throw new InvalidOperationException("La cadena de conexion 'ConnectionStrings:Redis' (o variable de entorno 'ConnectionStrings__Redis') no esta configurada.");
                }
                var options = ConfigurationOptions.Parse(redisUrl);
                options.AbortOnConnectFail = false; // No falla en el inicio si Redis no responde
                options.ConnectTimeout = 5000;
                options.SyncTimeout = 5000;
                
                return ConnectionMultiplexer.Connect(options);
            });

            // Registrar HttpClient tipado para Nominatim
            services.AddHttpClient<IGeocodingService, NominatimGeocodingService>(client =>
            {
                var baseUrl = configuration["ReverseGeocoding:BaseUrl"] ?? "https://nominatim.openstreetmap.org";
                var userAgent = configuration["ReverseGeocoding:UserAgent"] ?? "LendingSystem/1.0";
                var timeoutSeconds = configuration.GetValue<int>("ReverseGeocoding:TimeoutSeconds", 10);

                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
                client.DefaultRequestHeaders.Add("User-Agent", userAgent);
            });

            return services;
        }
    }
}
