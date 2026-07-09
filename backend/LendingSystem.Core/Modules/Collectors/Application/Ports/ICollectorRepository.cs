using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;

namespace LendingSystem.Core.Modules.Collectors.Application.Ports
{
    public interface ICollectorRepository
    {
        Task AddAsync(Collector collector, CancellationToken ct);
        Task<bool> ExistsByPhoneNumberAsync(Guid tenantId, string phoneNumber, CancellationToken ct);
        Task<Collector?> GetOfficeBoxByTenantIdAsync(Guid tenantId, CancellationToken ct);
        Task<Collector?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<CollectorListItemDto>> GetCollectorsByTenantIdAsync(Guid tenantId, CancellationToken ct);
        Task<Collector?> GetByIdAndTenantIdAsync(Guid tenantId, Guid id, CancellationToken ct);
        void Update(Collector collector);
    }
}