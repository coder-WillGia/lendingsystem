using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Entities;

namespace LendingSystem.Core.Modules.Loans.Domain.Repositories
{
    public interface ILoanConfigurationRepository
    {
        Task<LoanConfiguration?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<LoanConfiguration>> ListActiveAsync(CancellationToken cancellationToken = default);
        Task<(List<LoanConfiguration> Items, int TotalCount)> ListActivePagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
