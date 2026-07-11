using System;
using System.Collections.Generic;
using MediatR;

using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetTenantCustomers
{
    public sealed record GetTenantCustomersQuery(
        Guid TenantId,
        int Page = 1,
        int PageSize = 10
    ) : IRequest<PagedResult<CustomerListItemDto>>;

    public sealed record CustomerListItemDto(
        Guid CustomerId,
        string FullName,
        string PhoneNumber,
        bool IsActive,
        string NationalId
    );
}
