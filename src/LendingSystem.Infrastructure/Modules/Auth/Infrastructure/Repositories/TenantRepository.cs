using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Repositories
{
    public sealed class TenantRepository : ITenantRepository
    {
        private readonly ApplicationDbContext _context;

        public TenantRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Tenant tenant)
        {
            await _context.Tenants.AddAsync(tenant);
        }

        public async Task<bool> ExistsByRucAsync(string ruc)
        {
            return await _context.Tenants
                .IgnoreQueryFilters()
                .AnyAsync(t => t.Ruc == ruc);
        }

        public async Task<Tenant?> FindByIdAsync(Guid id)
        {
            return await _context.Tenants
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
