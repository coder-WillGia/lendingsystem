using System;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Loans.Application.SimulateLoan
{
    public sealed record SimulateLoanResult(
        decimal PrincipalAmount,
        decimal InterestRate,
        int TermInDays,
        decimal InterestAmount,
        decimal TotalDue,
        decimal InstallmentBaseAmount,
        int TotalInstallments,
        DateOnly FirstPaymentDate,
        DateOnly LastPaymentDate,
        bool ExcludeSundays,
        bool HasAdjustment,
        int AdjustedInstallmentNumber,
        decimal AdjustedInstallmentAmount,
        PagedResult<SimulatedInstallmentDto> Installments
    );

    public sealed record SimulatedInstallmentDto(
        int InstallmentNumber,
        DateOnly DueDate,
        decimal Amount
    );
}
