using System;

namespace LendingSystem.Core.Modules.Shared.Domain.Repositories
{
    public interface ITenantProvider
    {
        Guid? GetTenantId();
    }
}