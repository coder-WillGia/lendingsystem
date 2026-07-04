using System;
using System.Collections.Generic;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.GetTenants
{
    public sealed record GetTenantsWithAdminsQuery() : IRequest<List<TenantWithAdminDto>>;
}
