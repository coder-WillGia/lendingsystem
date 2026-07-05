using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Repositories
{
    public interface IRoleRepository
    {
        Task<Role?> FindByNameAsync(string name);
        Task<Role?> FindByCodeAsync(string code);
        Task<List<Role>> FindByIdsAsync(IEnumerable<Guid> ids);
        Task<Role?> FindByIdAsync(Guid id);
        Task<List<Role>> FindAssignableRolesAsync(IEnumerable<Guid> sourceRoleIds);
        Task<bool> CanAssignRoleAsync(IEnumerable<Guid> sourceRoleIds, Guid targetRoleId);
    }
}
