using System.Threading;
using System.Threading.Tasks;

namespace LendingSystem.Core.Modules.Shared.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
