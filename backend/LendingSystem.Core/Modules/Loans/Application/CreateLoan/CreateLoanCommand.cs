using System;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public record CreateLoanCommand(
        Guid CustomerId,
        Guid? CreatedByCollectorId,
        Guid CreatedByUserId,
        decimal Amount,
        Guid LoanConfigId,
        DateOnly FirstPaymentDate,
        bool ExcludeSundays,
        bool IsAdmin,
        string? AdjustmentPosition,
        bool ForceDuplicate = false
    ) : IRequest<Guid>;
}