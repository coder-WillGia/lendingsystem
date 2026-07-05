using MediatR;
using System;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.CreateCustomer
{
    public sealed record CreateCustomerCommand(
        Guid TenantId,
        string Name,
        string PhoneNumber,
        string Address,
        string? BusinessName,
        string NationalId,
        double? Latitude,
        double? Longitude
    ) : IRequest<Result<CreateCustomerResult>>;
}
