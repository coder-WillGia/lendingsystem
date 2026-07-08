using System.Threading;
using System.Threading.Tasks;

namespace LendingSystem.Core.Modules.Shared.Application.Ports
{
    public interface IReverseGeocodingService
    {
        Task<string> GetAddressFromCoordinatesAsync(double latitude, double longitude, CancellationToken cancellationToken);
    }
}
