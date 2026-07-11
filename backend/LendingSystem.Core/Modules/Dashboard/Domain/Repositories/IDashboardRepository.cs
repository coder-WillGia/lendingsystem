using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Dashboard.Domain.Models;

namespace LendingSystem.Core.Modules.Dashboard.Domain.Repositories
{
    public interface IDashboardRepository
    {
        Task<DashboardSummary> GetSummaryAsync(Guid tenantId, CancellationToken cancellationToken);
    }
}
