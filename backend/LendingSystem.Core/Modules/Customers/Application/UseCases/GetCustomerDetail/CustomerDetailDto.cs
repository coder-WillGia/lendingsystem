using System;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetCustomerDetail
{
    public sealed record CustomerDetailDto(
        Guid Id,
        string Name,
        string PhoneNumber,
        string Address,
        string? BusinessName,
        string NationalId,
        double? Latitude,
        double? Longitude,
        bool IsActive
    );
}
