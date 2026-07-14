using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Entities;

namespace LendingSystem.Core.Modules.Loans.Domain.Repositories
{
    public interface ILoanRepository
    {
        Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Loan?> GetActiveByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task<List<Loan>> GetActiveLoansByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Loan>> GetActiveByCollectorIdAsync(Guid collectorId, CancellationToken cancellationToken = default);
        Task AddAsync(Loan loan, CancellationToken cancellationToken = default);
        void Update(Loan loan);
        Task<IEnumerable<Loan>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Loan> Items, int TotalCount)> ListByTenantPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken cancellationToken = default);
        Task<List<Installment>> GetPaidInstallmentsByLoanIdsAsync(List<Guid> loanIds, CancellationToken cancellationToken = default);
        Task<bool> HasDuplicateLoanOnSameDayAsync(Guid tenantId, Guid customerId, decimal principalAmount, CancellationToken cancellationToken = default);
    }
}