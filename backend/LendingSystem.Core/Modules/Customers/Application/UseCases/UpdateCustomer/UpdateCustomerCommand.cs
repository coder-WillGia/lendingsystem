using System;
using MediatR;
using LendingSystem.Core.Modules.Customers.Application.UseCases;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.UpdateCustomer
{
    public sealed record UpdateCustomerCommand(
        Guid TenantId,
        Guid CustomerId,
        string Name,
        string PhoneNumber,
        string? BusinessName,
        string NationalId,
        double Latitude,
        double Longitude,
        bool IsActive
    ) : IRequest<Result<UpdateCustomerResult>>;
}
