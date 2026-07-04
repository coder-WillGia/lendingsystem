using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.CashMovements.Infrastructure
{
    public class CashMovementRepository : ICashMovementRepository
    {
        private readonly ApplicationDbContext _context;

        public CashMovementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(CashMovement movement, CancellationToken cancellationToken = default)
        {
            await _context.CashMovements.AddAsync(movement, cancellationToken);
        }
    }
}