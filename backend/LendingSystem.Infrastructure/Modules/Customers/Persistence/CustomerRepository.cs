using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.Customers.Persistence
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct)
        {
            // Ignoramos filtros de consulta globales (como is_deleted) para validar existencia física real
            // ya que el índice único UNIQUE(tenant_id, national_id) en PostgreSQL abarca toda la tabla.
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.TenantId == tenantId && c.NationalId == nationalId, ct);
        }

        public async Task<bool> ExistsByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.TenantId == tenantId && c.PhoneNumber == phoneNumber, ct);
        }

        public async Task AddAsync(Customer customer, CancellationToken ct)
        {
            await _context.Set<Customer>().AddAsync(customer, ct);
        }

        public async Task<Customer?> GetByIdAsync(Guid tenantId, Guid customerId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == customerId, ct);
        }

        public async Task<IEnumerable<Customer>> ListByTenantAsync(Guid tenantId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .Where(c => c.TenantId == tenantId)
                .ToListAsync(ct);
        }

        public void Update(Customer customer)
        {
            _context.Set<Customer>().Update(customer);
        }

        public async Task<bool> ExistsActiveByIdAsync(Guid tenantId, Guid customerId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .AnyAsync(c => c.TenantId == tenantId && c.Id == customerId && c.IsActive && !c.IsDeleted, ct);
        }

        public async Task<(List<Customer> Items, int TotalCount)> ListByTenantPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct)
        {
            var baseQuery = _context.Set<Customer>()
                .Where(c => c.TenantId == tenantId && !c.IsDeleted);

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Customer?> GetByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.NationalId == nationalId, ct);
        }

        public async Task<Customer?> GetByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.PhoneNumber == phoneNumber, ct);
        }
    }
}
