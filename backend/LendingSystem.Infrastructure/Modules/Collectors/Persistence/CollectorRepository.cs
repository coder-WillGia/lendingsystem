using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Infrastructure.Persistence;

using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;

namespace LendingSystem.Infrastructure.Modules.Collectors.Persistence
{
    public class CollectorRepository : ICollectorRepository
    {
        private readonly ApplicationDbContext _context;

        public CollectorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Collector collector, CancellationToken ct)
        {
            await _context.Set<Collector>().AddAsync(collector, ct);
        }

        public async Task<bool> ExistsByPhoneNumberAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.TenantId == tenantId && c.PhoneNumber == phoneNumber && !c.IsDeleted, ct);
        }

        public async Task<Collector?> GetOfficeBoxByTenantIdAsync(Guid tenantId, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.IsOfficeBox && !c.IsDeleted, ct);
        }

        public async Task<Collector?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);
        }

        public async Task<List<LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors.CollectorListItemDto>> GetCollectorsByTenantIdAsync(Guid tenantId, CancellationToken ct)
        {
            return await _context.Collectors
                .IgnoreQueryFilters()
                .Where(c => c.TenantId == tenantId && !c.IsDeleted && !c.IsOfficeBox)
                .Select(c => new LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors.CollectorListItemDto(
                    c.Id,
                    c.UserId,
                    _context.Users.IgnoreQueryFilters().Where(u => u.Id == c.UserId).Select(u => u.FullName).FirstOrDefault() ?? "Sin nombre",
                    _context.Users.IgnoreQueryFilters().Where(u => u.Id == c.UserId).Select(u => u.Email).FirstOrDefault() ?? "",
                    c.PhoneNumber,
                    c.IsActive
                ))
                .ToListAsync(ct);
        }

        public async Task<(List<LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors.CollectorListItemDto> Items, int TotalCount)> GetCollectorsByTenantIdPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct)
        {
            var baseQuery = _context.Collectors
                .IgnoreQueryFilters()
                .Where(c => c.TenantId == tenantId && !c.IsDeleted && !c.IsOfficeBox);

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors.CollectorListItemDto(
                    c.Id,
                    c.UserId,
                    _context.Users.IgnoreQueryFilters().Where(u => u.Id == c.UserId).Select(u => u.FullName).FirstOrDefault() ?? "Sin nombre",
                    _context.Users.IgnoreQueryFilters().Where(u => u.Id == c.UserId).Select(u => u.Email).FirstOrDefault() ?? "",
                    c.PhoneNumber,
                    c.IsActive
                ))
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Collector?> GetByIdAndTenantIdAsync(Guid tenantId, Guid id, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == id && !c.IsDeleted, ct);
        }

        public async Task<Collector?> GetByUserIdIncludingDeletedAsync(Guid userId, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .IgnoreQueryFilters()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId, ct);
        }

        public async Task<Collector?> GetByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .IgnoreQueryFilters()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.PhoneNumber == phoneNumber, ct);
        }

        public async Task<bool> HasDeviceCredentialsAsync(Guid collectorId, CancellationToken ct)
        {
            return await _context.Set<CollectorAppCredential>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.CollectorId == collectorId, ct);
        }

        public void Update(Collector collector)
        {
            _context.Set<Collector>().Update(collector);
        }
    }
}
