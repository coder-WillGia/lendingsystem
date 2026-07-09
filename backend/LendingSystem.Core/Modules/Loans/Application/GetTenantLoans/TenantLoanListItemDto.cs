using System;

namespace LendingSystem.Core.Modules.Loans.Application.GetTenantLoans
{
    public sealed record TenantLoanListItemDto(
        Guid Id,
        Guid CustomerId,
        string CustomerName,
        decimal PrincipalAmount,
        decimal InterestRate,
        decimal TotalToPay,
        decimal OutstandingBalance,
        string Status,
        DateTime StartDate,
        DateOnly DueDate
    );
}
