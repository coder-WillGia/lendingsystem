using LendingSystem.WebApi.Modules.Geocoding.Api;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Geocoding.Api
{
    public static class GeocodingModuleEndpointRegistration
    {
        public static IEndpointRouteBuilder MapGeocodingModuleEndpoints(this IEndpointRouteBuilder app)
        {
            new SearchAddressEndpoint().MapEndpoint(app);
            return app;
        }
    }
}
