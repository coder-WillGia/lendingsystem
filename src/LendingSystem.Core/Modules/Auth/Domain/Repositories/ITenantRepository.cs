using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Repositories
{
    public interface ITenantRepository
    {
        Task AddAsync(Tenant tenant);
        Task<bool> ExistsByRucAsync(string ruc);
        Task<Tenant?> FindByIdAsync(Guid id);
    }
}
