using System.Threading;
using System.Threading.Tasks;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.Ports
{
    public interface ICloudinaryService
    {
        Task<bool> DestroyRawResourceAsync(string publicId, CancellationToken ct);
    }
}
