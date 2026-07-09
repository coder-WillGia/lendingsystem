using System;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    public sealed record InstallmentDto(
        Guid Id,
        int InstallmentNumber,
        DateOnly DueDate,
        decimal Amount,
        decimal PaidAmount,
        string Status,
        DateTime? PaidAt
    );
}
