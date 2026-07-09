using System;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetTenantLoans
{
    public sealed record GetTenantLoansQuery(
        Guid TenantId,
        int Page,
        int PageSize
    ) : IRequest<PagedResult<TenantLoanListItemDto>>;
}
