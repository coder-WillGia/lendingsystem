using System;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<LoanConfiguration?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Set<LoanConfiguration>()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<List<LoanConfiguration>> ListActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Set<LoanConfiguration>()
                .Where(c => c.IsActive)
                .OrderBy(c => c.TermInDays)
                .ToListAsync(cancellationToken);
        }

        public async Task<(List<LoanConfiguration> Items, int TotalCount)> ListActivePagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _context.Set<LoanConfiguration>()
                .Where(c => c.IsActive)
                .OrderBy(c => c.TermInDays);

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
