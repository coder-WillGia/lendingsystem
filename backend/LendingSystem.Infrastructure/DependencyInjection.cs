using LendingSystem.Infrastructure.Modules;
using LendingSystem.Infrastructure.Modules.Geocoding;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddPersistenceInfrastructure(configuration)
                .AddAuthenticationInfrastructure(configuration)
                .AddAuthorizationInfrastructure()
                .AddFeatureModules()
                .AddGeocodingModule(configuration);

            // Registrar HttpClient tipado para el servicio de Geolocalización
            services.AddHttpClient<LendingSystem.Core.Modules.Shared.Application.Ports.IReverseGeocodingService, LendingSystem.Infrastructure.Modules.Shared.Geolocation.NominatimReverseGeocodingService>(client =>
            {
                var baseUrl = configuration["ReverseGeocoding:BaseUrl"] ?? "https://nominatim.openstreetmap.org";
                var userAgent = configuration["ReverseGeocoding:UserAgent"] ?? "LendingSystem/1.0";
                var timeoutSeconds = configuration.GetValue<int>("ReverseGeocoding:TimeoutSeconds", 10);

                client.BaseAddress = new System.Uri(baseUrl);
                client.Timeout = System.TimeSpan.FromSeconds(timeoutSeconds);
                client.DefaultRequestHeaders.Add("User-Agent", userAgent);
            });

            return services;
        }
    }
}
