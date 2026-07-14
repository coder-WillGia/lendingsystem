using System;
using LendingSystem.Core.Modules.Loans.Application.GetTenantLoans;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetActiveLoansByCustomer
{
    public sealed record GetActiveLoansByCustomerQuery(
        Guid TenantId,
        Guid CustomerId,
        int Page,
        int PageSize
    ) : IRequest<PagedResult<TenantLoanListItemDto>>;
}
