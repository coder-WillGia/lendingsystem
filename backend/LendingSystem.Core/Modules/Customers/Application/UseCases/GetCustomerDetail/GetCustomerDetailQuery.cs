using System;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetCustomerDetail
{
    public sealed record GetCustomerDetailQuery(
        Guid TenantId,
        Guid CustomerId
    ) : IRequest<CustomerDetailDto?>;
}
