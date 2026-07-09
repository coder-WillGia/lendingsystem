using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Entities;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.Ports
{
    public interface IApkBuildRepository
    {
        Task AddAsync(ApkBuild apkBuild, CancellationToken ct);
        Task<ApkBuild?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<ApkBuild?> GetActiveByCollectorIdAsync(Guid collectorId, CancellationToken ct);
        Task<IEnumerable<ApkBuild>> GetHistoryByCollectorIdAsync(Guid collectorId, CancellationToken ct);
        void Update(ApkBuild apkBuild);
    }
}

