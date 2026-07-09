using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Domain.Entities;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.Payments.Persistence
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            await _context.Payments.AddAsync(payment, cancellationToken);
        }

        public async Task<(List<PaymentDetailResultDto> Items, int TotalCount)> SearchDetailedPaymentsAsync(
            Guid tenantId,
            Guid? loanId,
            Guid? customerId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var baseQuery = from p in _context.Payments
                            join l in _context.Loans on p.LoanId equals l.Id
                            join c in _context.Customers on l.CustomerId equals c.Id
                            join col in _context.Collectors on p.CollectorId equals col.Id
                            join u in _context.Users on col.UserId equals u.Id
                            where p.TenantId == tenantId && !p.IsDeleted
                            select new { p, l, c, col, u };

            if (loanId.HasValue && loanId.Value != Guid.Empty)
            {
                baseQuery = baseQuery.Where(x => x.p.LoanId == loanId.Value);
            }

            if (customerId.HasValue && customerId.Value != Guid.Empty)
            {
                baseQuery = baseQuery.Where(x => x.l.CustomerId == customerId.Value);
            }

            baseQuery = baseQuery.OrderByDescending(x => x.p.PaidAt);

            int totalCount = await baseQuery.CountAsync(cancellationToken);

            var rawItems = await baseQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var items = rawItems.Select(x => new PaymentDetailResultDto(
                x.p.Id,
                x.p.LoanId,
                x.l.CustomerId,
                x.c.Name,
                x.p.CollectorId,
                x.u.FullName,
                x.p.AmountPaid.Amount,
                x.p.PaidAt,
                x.p.Location.Latitude,
                x.p.Location.Longitude,
                x.p.CollectionAddress,
                x.p.Notes
            )).ToList();

            return (items, totalCount);
        }

    }
}

