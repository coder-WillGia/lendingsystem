using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Infrastructure.Persistence;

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
    }
}
