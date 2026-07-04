using System;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.GetTenants
{
    public sealed record GetTenantDetailQuery(Guid TenantId) : IRequest<TenantDetailDto?>;
}
