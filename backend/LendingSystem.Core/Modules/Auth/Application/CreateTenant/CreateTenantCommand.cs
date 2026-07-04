using System;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.CreateTenant
{
    public sealed record CreateTenantCommand(
        string TenantName,
        string BusinessName,
        string Ruc,
        string AdminFullName,
        string AdminEmail,
        string AdminPassword
    ) : IRequest<Guid>;
}
