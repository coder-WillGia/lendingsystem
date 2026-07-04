using System.Threading.Tasks;

namespace LendingSystem.Core.Modules.Auth.Domain.Policies
{
    public interface IRoleAssignmentPolicy
    {
        Task<bool> CanAssignRoleAsync(IEnumerable<Guid> currentUserRoleIds, Guid targetRoleId);
        Task<IEnumerable<Guid>> GetAssignableRoleIdsAsync(IEnumerable<Guid> currentUserRoleIds);
    }
}
