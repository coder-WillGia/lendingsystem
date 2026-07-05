using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Repositories
{
    public sealed class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Role?> FindByNameAsync(string name)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == name && r.IsActive);
        }

        public async Task<Role?> FindByCodeAsync(string code)
        {
            // Ojo: Actualmente buscamos por Name en base de datos ya que representa el código estable.
            // Si en el futuro agregamos una columna 'code', solo cambiaremos esta línea.
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == code && r.IsActive);
        }

        public async Task<List<Role>> FindByIdsAsync(IEnumerable<Guid> ids)
        {
            return await _context.Roles
                .Where(r => ids.Contains(r.Id) && r.IsActive)
                .ToListAsync();
        }

        public async Task<Role?> FindByIdAsync(Guid id)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == id && r.IsActive);
        }

        public async Task<List<Role>> FindAssignableRolesAsync(IEnumerable<Guid> sourceRoleIds)
        {
            return await _context.RoleAssignments
                .Where(ra => sourceRoleIds.Contains(ra.SourceRoleId))
                .Select(ra => ra.TargetRole)
                .Where(r => r.IsActive)
                .Distinct()
                .ToListAsync();
        }

        public async Task<bool> CanAssignRoleAsync(IEnumerable<Guid> sourceRoleIds, Guid targetRoleId)
        {
            return await _context.RoleAssignments
                .AnyAsync(ra => sourceRoleIds.Contains(ra.SourceRoleId) && ra.TargetRoleId == targetRoleId);
        }
    }
}
