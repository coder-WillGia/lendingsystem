using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;

namespace LendingSystem.Core.Modules.CashMovements.Domain.Repositories
{
    public interface ICashMovementRepository
    {
        Task AddAsync(CashMovement movement, CancellationToken cancellationToken = default);
    }
}