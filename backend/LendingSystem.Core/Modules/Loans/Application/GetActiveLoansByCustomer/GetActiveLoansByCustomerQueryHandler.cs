using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Application.GetTenantLoans;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetActiveLoansByCustomer
{
    public sealed class GetActiveLoansByCustomerQueryHandler : IRequestHandler<GetActiveLoansByCustomerQuery, PagedResult<TenantLoanListItemDto>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetActiveLoansByCustomerQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<PagedResult<TenantLoanListItemDto>> Handle(GetActiveLoansByCustomerQuery request, CancellationToken cancellationToken)
        {
            var loans = await _loanRepository.GetActiveLoansByCustomerIdAsync(request.CustomerId, cancellationToken);
            
            var tenantLoans = loans
                .Where(l => l.TenantId == request.TenantId)
                .Select(l => new TenantLoanListItemDto(
                    Id: l.Id,
                    CustomerId: l.CustomerId,
                    CustomerName: l.Customer?.Name ?? "Cliente Desconocido",
                    CustomerNationalId: l.Customer?.NationalId ?? string.Empty,
                    PrincipalAmount: l.PrincipalAmount.Amount,
                    InterestRate: l.InterestRate,
                    TotalToPay: l.TotalDue.Amount,
                    AmountPaid: l.TotalDue.Amount - l.OutstandingBalance.Amount,
                    OutstandingBalance: l.OutstandingBalance.Amount,
                    Status: l.Status.ToString(),
                    StartDate: l.StartDate,
                    DueDate: l.DueDate,
                    TotalInstallments: l.TotalInstallments
                ))
                .ToList();

            int totalCount = tenantLoans.Count;
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var pagedItems = tenantLoans
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return PagedResult<TenantLoanListItemDto>.Create(pagedItems, totalCount, page, pageSize);
        }
    }
}
