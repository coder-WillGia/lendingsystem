using System;
using MediatR;
using LendingSystem.Core.Modules.Customers.Application.UseCases;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.DeleteCustomer
{
    public sealed record DeleteCustomerCommand(
        Guid TenantId,
        Guid CustomerId
    ) : IRequest<Result<Unit>>;
}
