namespace LendingSystem.Core.Modules.Geocoding.Domain.Models
{
    public record GeocodingResult(
        double Latitude,
        double Longitude,
        string DisplayName
    );
}
