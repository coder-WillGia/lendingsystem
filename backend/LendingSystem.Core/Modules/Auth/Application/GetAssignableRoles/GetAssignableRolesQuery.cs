using System;
using System.Collections.Generic;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.GetAssignableRoles
{
    public sealed record GetAssignableRolesQuery(
        Guid CurrentUserId
    ) : IRequest<List<AssignableRoleResponse>>;

    public sealed record AssignableRoleResponse(
        string Id,
        string Name,
        string Description
    );
}
