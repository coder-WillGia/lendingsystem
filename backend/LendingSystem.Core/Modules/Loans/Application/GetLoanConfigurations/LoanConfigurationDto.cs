using System;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations
{
    public sealed record LoanConfigurationDto(
        Guid Id,
        int TermInDays,
        decimal InterestRate,
        bool IsActive
    );
}
