using System;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public record CreateLoanCommand(
        Guid CustomerId,
        Guid? CreatedByCollectorId,
        Guid CreatedByUserId,
        decimal Amount,
        int LoanConfigId,
        DateOnly FirstPaymentDate,
        DateOnly LastPaymentDate,
        bool ExcludeSundays,
        bool IsAdmin
    ) : IRequest<Guid>;
}