using System;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public record CreateLoanCommand(
        Guid CustomerId,
        Guid CreatedByCollectorId,
        decimal Amount,
        decimal InterestRate,
        int TermInDays,
        DateTime FirstPaymentDate
    ) : IRequest<Guid>;
}