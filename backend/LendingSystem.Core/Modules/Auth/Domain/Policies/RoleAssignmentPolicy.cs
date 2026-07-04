using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;

namespace LendingSystem.Core.Modules.Auth.Domain.Policies
{
    public sealed class RoleAssignmentPolicy : IRoleAssignmentPolicy
    {
        private readonly IRoleRepository _roleRepository;

        public RoleAssignmentPolicy(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<bool> CanAssignRoleAsync(IEnumerable<Guid> currentUserRoleIds, Guid targetRoleId)
        {
            var roleIds = currentUserRoleIds ?? Enumerable.Empty<Guid>();
            if (!roleIds.Any())
            {
                return false;
            }

            return await _roleRepository.CanAssignRoleAsync(roleIds, targetRoleId);
        }

        public async Task<IEnumerable<Guid>> GetAssignableRoleIdsAsync(IEnumerable<Guid> currentUserRoleIds)
        {
            var roleIds = currentUserRoleIds ?? Enumerable.Empty<Guid>();
            if (!roleIds.Any())
            {
                return Enumerable.Empty<Guid>();
            }

            var roles = await _roleRepository.FindAssignableRolesAsync(roleIds);
            return roles.Select(r => r.Id);
        }
    }
}
