using System;
using MediatR;

namespace LendingSystem.Core.Modules.Users.Application.CreatePlatformUser
{
    public sealed record CreatePlatformUserCommand(
        Guid TenantId,
        string FullName,
        string Email,
        string Password,
        Guid RoleId,
        Guid CurrentUserId
    ) : IRequest<Guid>;
}
