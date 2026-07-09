using System;
using System.Collections.Generic;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    public sealed record LoanScheduleDto(
        Guid LoanId,
        Guid CustomerId,
        string CustomerName,
        decimal PrincipalAmount,
        decimal TotalDue,
        decimal OutstandingBalance,
        string Status,
        List<InstallmentDto> Installments
    );
}
