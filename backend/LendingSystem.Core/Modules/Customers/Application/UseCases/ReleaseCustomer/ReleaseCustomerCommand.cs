using System;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.ReleaseCustomer
{
    public sealed record ReleaseCustomerCommand(
        Guid TenantId,
        Guid CustomerId,
        Guid CollectorId
    ) : IRequest<Result<bool>>;
}
