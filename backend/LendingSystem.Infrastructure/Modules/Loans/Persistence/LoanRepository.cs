using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Entities;
using LendingSystem.Core.Modules.Loans.Domain.Enums;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.Loans.Persistence
{
    public class LoanRepository : ILoanRepository
    {
        private readonly ApplicationDbContext _context;

        public LoanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Loans
                .Include(p => p.Customer)
                .Include(p => p.Installments)
                .Include(p => p.Payments)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<Loan?> GetActiveByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Loans
                .Include(p => p.Installments)
                .FirstOrDefaultAsync(p => p.CustomerId == customerId && 
                    (p.Status == LoanStatus.Active || p.Status == LoanStatus.Overdue), 
                    cancellationToken);
        }

        public async Task<List<Loan>> GetActiveLoansByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Loans
                .Include(p => p.Customer)
                .Include(p => p.Installments)
                .Where(p => p.CustomerId == customerId && !p.IsDeleted &&
                    (p.Status == LoanStatus.Active || p.Status == LoanStatus.Overdue))
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Loan>> GetActiveByCollectorIdAsync(Guid collectorId, CancellationToken cancellationToken = default)
        {
            return await _context.Loans
                .Include(p => p.Installments)
                .Where(p => p.CreatedByCollectorId == collectorId && 
                    (p.Status == LoanStatus.Active || p.Status == LoanStatus.Overdue))
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
        {
            await _context.Loans.AddAsync(loan, cancellationToken);
        }

        public void Update(Loan loan)
        {
            _context.Loans.Update(loan);
        }

        public async Task<IEnumerable<Loan>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.Loans
                .Include(p => p.Customer)
                .Where(p => p.TenantId == tenantId && !p.IsDeleted)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Loan> Items, int TotalCount)> ListByTenantPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _context.Loans
                .Include(p => p.Customer)
                .Where(p => p.TenantId == tenantId && !p.IsDeleted)
                .OrderByDescending(p => p.StartDate);

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<List<Installment>> GetPaidInstallmentsByLoanIdsAsync(List<Guid> loanIds, CancellationToken cancellationToken = default)
        {
            return await _context.Installments
                .Where(i => loanIds.Contains(i.LoanId) && i.Status == InstallmentStatus.Paid)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> HasDuplicateLoanOnSameDayAsync(Guid tenantId, Guid customerId, decimal principalAmount, CancellationToken cancellationToken = default)
        {
            TimeZoneInfo peruZone;
            try
            {
                peruZone = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                peruZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
            }

            var localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, peruZone);
            var localStart = new DateTime(localNow.Year, localNow.Month, localNow.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var startOfTodayUtc = TimeZoneInfo.ConvertTimeToUtc(localStart, peruZone);
            var endOfTodayUtc = startOfTodayUtc.AddDays(1);

            return await _context.Loans
                .AnyAsync(l => l.TenantId == tenantId &&
                               l.CustomerId == customerId &&
                               !l.IsDeleted &&
                               l.PrincipalAmount.Amount == principalAmount &&
                               l.CreatedAt >= startOfTodayUtc &&
                               l.CreatedAt < endOfTodayUtc, cancellationToken);
        }
    }
}

