using System;
using System.Collections.Generic;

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
        List<SimulatedInstallmentDto> Installments
    );

    public sealed record SimulatedInstallmentDto(
        int InstallmentNumber,
        DateOnly DueDate,
        decimal Amount
    );
}
