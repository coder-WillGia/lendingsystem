using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Entities;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.Loans.Persistence
{
    public class LoanConfigurationRepository : ILoanConfigurationRepository
    {
        private readonly ApplicationDbContext _context;

        public LoanConfigurationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LoanConfiguration?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Set<LoanConfiguration>()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
    }
}
