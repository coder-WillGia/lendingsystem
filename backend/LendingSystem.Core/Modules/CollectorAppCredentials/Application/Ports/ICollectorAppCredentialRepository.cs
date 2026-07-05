using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports
{
    public interface ICollectorAppCredentialRepository
    {
        Task AddAsync(CollectorAppCredential credential, CancellationToken ct);
        Task<CollectorAppCredential?> GetActiveByCredentialHashAsync(string hash, CancellationToken ct);
        Task<IEnumerable<CollectorAppCredential>> GetByCollectorIdAsync(Guid collectorId, CancellationToken ct);
        Task<CollectorAppCredential?> GetByInstallationIdAsync(Guid installationId, CancellationToken ct);
        Task<bool> ExistsActiveForCollectorAsync(Guid collectorId, CancellationToken ct);
        Task<Collector?> GetCollectorByIdAsync(Guid collectorId, CancellationToken ct);
        Task RevokeAsync(Guid id, Guid? revokedByUserId, string? rotationReason, CancellationToken ct);
        Task UpdateDeviceInfoAsync(Guid id, Guid installationId, string? deviceName, string? deviceModel, CancellationToken ct);
        Task UpdateLastUsedAsync(Guid id, CancellationToken ct);
        Task UpdateLastVersionCheckAsync(Guid id, CancellationToken ct);
        void Update(CollectorAppCredential credential);
    }
}
