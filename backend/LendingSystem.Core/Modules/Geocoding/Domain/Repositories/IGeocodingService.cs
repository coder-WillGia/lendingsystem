using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Geocoding.Domain.Models;

namespace LendingSystem.Core.Modules.Geocoding.Domain.Repositories
{
    public interface IGeocodingService
    {
        Task<GeocodingResult?> SearchAddressAsync(string address, CancellationToken cancellationToken);
    }
}
