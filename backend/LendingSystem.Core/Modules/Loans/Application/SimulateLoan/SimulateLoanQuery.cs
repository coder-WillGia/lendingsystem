using System;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.SimulateLoan
{
    public sealed record SimulateLoanQuery(
        decimal Amount,
        Guid LoanConfigId,
        DateOnly FirstPaymentDate,
        bool ExcludeSundays,
        int Page,
        int PageSize,
        string AdjustmentPosition = "last"
    ) : IRequest<SimulateLoanResult>;
}
