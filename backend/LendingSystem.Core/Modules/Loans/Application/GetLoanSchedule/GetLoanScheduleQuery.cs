using System;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    public sealed record GetLoanScheduleQuery(
        Guid TenantId,
        Guid LoanId
    ) : IRequest<LoanScheduleDto?>;
}
