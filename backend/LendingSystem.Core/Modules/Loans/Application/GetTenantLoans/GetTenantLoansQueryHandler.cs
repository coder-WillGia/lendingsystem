using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Enums;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetTenantLoans
{
    public sealed class GetTenantLoansQueryHandler : IRequestHandler<GetTenantLoansQuery, PagedResult<TenantLoanListItemDto>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetTenantLoansQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<PagedResult<TenantLoanListItemDto>> Handle(GetTenantLoansQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (loans, totalCount) = await _loanRepository.ListByTenantPagedAsync(request.TenantId, page, pageSize, cancellationToken);

            var dtos = loans.Select(l =>
            {
                // AmountPaid = TotalDue - OutstandingBalance (lo que ya fue cobrado)
                decimal amountPaid = l.TotalDue.Amount - l.OutstandingBalance.Amount;

                return new TenantLoanListItemDto(
                    Id: l.Id,
                    CustomerId: l.CustomerId,
                    CustomerName: l.Customer?.Name ?? "Cliente Desconocido",
                    CustomerNationalId: l.Customer?.NationalId ?? "N/A",
                    PrincipalAmount: l.PrincipalAmount.Amount,
                    InterestRate: l.InterestRate * 100, // Devolver como porcentaje (ej. 22.40)
                    TotalToPay: l.TotalDue.Amount,
                    AmountPaid: amountPaid,
                    OutstandingBalance: l.OutstandingBalance.Amount,
                    Status: l.Status.ToString(),
                    StartDate: l.StartDate,
                    DueDate: l.DueDate,
                    TotalInstallments: l.TotalInstallments
                );
            }).ToList();

            return PagedResult<TenantLoanListItemDto>.Create(dtos, totalCount, page, pageSize);
        }
    }
}
