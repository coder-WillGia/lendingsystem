using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Policies;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.GetAssignableRoles
{
    public sealed class GetAssignableRolesQueryHandler : IRequestHandler<GetAssignableRolesQuery, List<AssignableRoleResponse>>
    {
        private readonly IUserRepository        _userRepository;
        private readonly IRoleAssignmentPolicy  _roleAssignmentPolicy;
        private readonly IRoleRepository        _roleRepository;

        public GetAssignableRolesQueryHandler(
            IUserRepository userRepository,
            IRoleAssignmentPolicy roleAssignmentPolicy,
            IRoleRepository roleRepository)
        {
            _userRepository       = userRepository;
            _roleAssignmentPolicy = roleAssignmentPolicy;
            _roleRepository       = roleRepository;
        }

        public async Task<List<AssignableRoleResponse>> Handle(GetAssignableRolesQuery request, CancellationToken cancellationToken)
        {
            // 1. Fetch current user from database to resolve their roles (secure and fresh)
            var currentUser = await _userRepository.FindByIdWithRolesAsync(request.CurrentUserId);
            if (currentUser == null)
            {
                return new List<AssignableRoleResponse>();
            }

            var currentUserRoleIds = currentUser.UserRoles.Select(ur => ur.RoleId).ToList();

            // 2. Query assignable role IDs using the dynamic database policy
            var assignableIds = await _roleAssignmentPolicy.GetAssignableRoleIdsAsync(currentUserRoleIds);
            var assignableIdList = assignableIds.ToList();
            if (!assignableIdList.Any())
            {
                return new List<AssignableRoleResponse>();
            }

            var roles = await _roleRepository.FindByIdsAsync(assignableIdList);

            return roles.Select(r => new AssignableRoleResponse(
                Id: r.Id.ToString(),
                Name: r.Name,
                Description: r.Description ?? string.Empty
            )).ToList();
        }
    }
}
