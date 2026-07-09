using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetTenantLoans
{
    public sealed class GetTenantLoansQueryHandler : IRequestHandler<GetTenantLoansQuery, List<TenantLoanListItemDto>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetTenantLoansQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<List<TenantLoanListItemDto>> Handle(GetTenantLoansQuery request, CancellationToken cancellationToken)
        {
            var loans = await _loanRepository.ListByTenantAsync(request.TenantId, cancellationToken);

            return loans.Select(l => new TenantLoanListItemDto(
                Id: l.Id,
                CustomerId: l.CustomerId,
                CustomerName: l.Customer?.Name ?? "Cliente Desconocido",
                PrincipalAmount: l.PrincipalAmount.Amount,
                InterestRate: l.InterestRate * 100, // Devolver como porcentaje (ej. 18.90)
                TotalToPay: l.TotalDue.Amount,
                OutstandingBalance: l.OutstandingBalance.Amount,
                Status: l.Status.ToString(),
                StartDate: l.StartDate,
                DueDate: l.DueDate
            )).ToList();
        }
    }
}
