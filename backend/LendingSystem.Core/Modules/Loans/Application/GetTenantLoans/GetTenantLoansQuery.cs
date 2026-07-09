using System;
using System.Collections.Generic;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetTenantLoans
{
    public sealed record GetTenantLoansQuery(Guid TenantId) : IRequest<List<TenantLoanListItemDto>>;
}
