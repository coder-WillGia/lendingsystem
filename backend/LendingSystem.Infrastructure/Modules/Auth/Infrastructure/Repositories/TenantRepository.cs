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

        public async Task<List<TenantWithAdminDto>> FindAllWithAdminsAsync()
        {
            var query = from tenant in _context.Tenants.IgnoreQueryFilters()
                        join user in _context.Users.IgnoreQueryFilters() on tenant.Id equals user.TenantId into tenantUsers
                        from adminUser in tenantUsers
                            .Where(u => u.UserRoles.Any(ur => ur.Role.Name == "Admin"))
                            .Take(1)
                            .DefaultIfEmpty()
                        select new TenantWithAdminDto(
                            tenant.Id,
                            tenant.Name,
                            tenant.BusinessName,
                            tenant.Ruc,
                            tenant.IsActive,
                            tenant.CreatedAt,
                            adminUser != null ? adminUser.Id : (Guid?)null,
                            adminUser != null ? adminUser.FullName : null,
                            adminUser != null ? adminUser.Email : null
                        );

            return await query.ToListAsync();
        }

        public async Task<TenantDetailDto?> FindDetailWithAdminsAsync(Guid id)
        {
            var tenant = await _context.Tenants
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tenant == null)
            {
                return null;
            }

            var admins = await _context.Users
                .IgnoreQueryFilters()
                .Where(u => u.TenantId == id && u.UserRoles.Any(ur => ur.Role.Name == "Admin"))
                .Select(u => new TenantAdminUserDto(
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.IsActive
                ))
                .ToListAsync();

            var collectors = await _context.Collectors
                .IgnoreQueryFilters()
                .Where(c => c.TenantId == id && !c.IsDeleted && !c.IsOfficeBox)
                .Select(c => new TenantCollectorDto(
                    c.Id,
                    c.UserId,
                    _context.Users.IgnoreQueryFilters().Where(u => u.Id == c.UserId).Select(u => u.FullName).FirstOrDefault() ?? "Sin nombre",
                    _context.Users.IgnoreQueryFilters().Where(u => u.Id == c.UserId).Select(u => u.Email).FirstOrDefault() ?? "",
                    c.PhoneNumber,
                    c.IsActive
                ))
                .ToListAsync();

            var customers = await _context.Customers
                .IgnoreQueryFilters()
                .Where(c => c.TenantId == id && !c.IsDeleted)
                .Select(c => new TenantCustomerDto(
                    c.Id,
                    c.Name,
                    c.NationalId,
                    c.PhoneNumber,
                    c.IsActive
                ))
                .ToListAsync();

            return new TenantDetailDto(
                tenant.Id,
                tenant.Name,
                tenant.BusinessName,
                tenant.Ruc,
                tenant.IsActive,
                tenant.CreatedAt,
                admins,
                collectors,
                customers
            );
        }
    }
}
