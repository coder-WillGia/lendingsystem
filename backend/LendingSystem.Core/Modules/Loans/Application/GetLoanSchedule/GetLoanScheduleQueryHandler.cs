using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    public sealed class GetLoanScheduleQueryHandler : IRequestHandler<GetLoanScheduleQuery, LoanScheduleDto?>
    {
        private readonly ILoanRepository _loanRepository;

        public GetLoanScheduleQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<LoanScheduleDto?> Handle(GetLoanScheduleQuery request, CancellationToken cancellationToken)
        {
            var loan = await _loanRepository.GetByIdAsync(request.LoanId, cancellationToken);
            if (loan == null || loan.TenantId != request.TenantId || loan.IsDeleted)
            {
                return null;
            }

            var installmentsDto = loan.Installments
                .OrderBy(i => i.InstallmentNumber)
                .Select(i => new InstallmentDto(
                    Id: i.Id,
                    InstallmentNumber: i.InstallmentNumber,
                    DueDate: i.DueDate,
                    Amount: i.Amount.Amount,
                    PaidAmount: i.AmountPaid.Amount,
                    Status: i.Status.ToString(),
                    PaidAt: i.PaidAt
                )).ToList();

            return new LoanScheduleDto(
                LoanId: loan.Id,
                CustomerId: loan.CustomerId,
                CustomerName: loan.Customer?.Name ?? "Cliente Desconocido",
                PrincipalAmount: loan.PrincipalAmount.Amount,
                TotalDue: loan.TotalDue.Amount,
                OutstandingBalance: loan.OutstandingBalance.Amount,
                Status: loan.Status.ToString(),
                Installments: installmentsDto
            );
        }
    }
}
