using System.Collections.Generic;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Repositories
{
    public interface IRbacRouteRepository
    {
        Task<string?> GetLandingRouteByPermissionsAsync(List<string> permissionCodes);
        Task<List<RbacRoute>> GetRoutesByPermissionsAsync(List<string> permissionCodes);
    }
}
