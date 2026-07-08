using System;
using System.Collections.Generic;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetTenantCustomers
{
    public sealed record GetTenantCustomersQuery(Guid TenantId) : IRequest<List<CustomerListItemDto>>;

    public sealed record CustomerListItemDto(
        Guid CustomerId,
        string FullName,
        string PhoneNumber,
        bool IsActive
    );
}
