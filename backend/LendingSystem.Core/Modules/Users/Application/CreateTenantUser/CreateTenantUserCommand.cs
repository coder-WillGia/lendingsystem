using System;
using MediatR;

namespace LendingSystem.Core.Modules.Users.Application.CreateTenantUser
{
    public sealed record CreateTenantUserCommand(
        string FullName,
        string Email,
        string Password,
        Guid RoleId,
        Guid CurrentUserId
    ) : IRequest<Guid>;
}
