using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User?> FindByEmailAsync(string email);
        Task<User?> FindByIdWithRolesAsync(Guid userId);
        Task AddAsync(User user);
        Task<bool> ExistsByEmailAsync(string email);
        Task<User?> FindByEmailIncludingDeletedAsync(string email);
    }
}
