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
        Task<bool> ExistsActiveForCollectorAsync(Guid collectorId, CancellationToken ct);
        Task<Collector?> GetCollectorByIdAsync(Guid collectorId, CancellationToken ct);
        void Update(CollectorAppCredential credential);
    }
}
