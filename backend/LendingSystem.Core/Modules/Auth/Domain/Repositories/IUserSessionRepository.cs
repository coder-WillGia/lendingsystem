using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Repositories
{
    public interface IUserSessionRepository
    {
        Task<UserSession?> GetBySessionIdAsync(Guid sessionId);
        Task AddAsync(UserSession session);
        Task RevokeAllUserSessionsAsync(Guid userId);
        Task SaveChangesAsync();
    }
}
