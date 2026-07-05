using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.AppVersions.Domain.Entities;
using LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.AppVersions.Application.Ports
{
    public interface IAppVersionRepository
    {
        Task AddAsync(AppVersion appVersion, CancellationToken ct);
        Task<AppVersion?> GetLatestActiveVersionAsync(AppPlatform platform, CancellationToken ct);
        Task<AppVersion?> GetByPlatformAndBuildNumberAsync(AppPlatform platform, int buildNumber, CancellationToken ct);
        Task<IEnumerable<AppVersion>> ListActiveByPlatformAsync(AppPlatform platform, CancellationToken ct);
    }
}
