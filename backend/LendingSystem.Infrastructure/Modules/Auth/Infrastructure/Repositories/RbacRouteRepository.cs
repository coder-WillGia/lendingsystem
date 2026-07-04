using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Repositories
{
    public sealed class RbacRouteRepository : IRbacRouteRepository
    {
        private readonly ApplicationDbContext _context;

        public RbacRouteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string?> GetLandingRouteByPermissionsAsync(List<string> permissionCodes)
        {
            return await _context.RbacRoutes
                .Include(r => r.Permission)
                .Where(r => permissionCodes.Contains(r.Permission.Code) && r.IsLanding)
                .Select(r => r.Path)
                .FirstOrDefaultAsync();
        }

        public async Task<List<RbacRoute>> GetRoutesByPermissionsAsync(List<string> permissionCodes)
        {
            return await _context.RbacRoutes
                .Include(r => r.Permission)
                .Where(r => permissionCodes.Contains(r.Permission.Code))
                .OrderBy(r => r.IsLanding ? 0 : 1)
                .ThenBy(r => r.Name)
                .ToListAsync();
        }
    }
}
