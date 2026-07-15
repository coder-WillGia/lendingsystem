using System;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.ReserveCustomer
{
    public sealed record ReserveCustomerCommand(
        Guid TenantId,
        Guid CustomerId,
        Guid CollectorId,
        double? CollectorLatitude = null,
        double? CollectorLongitude = null,
        int DurationInMinutes = 30
    ) : IRequest<Result<bool>>;
}
