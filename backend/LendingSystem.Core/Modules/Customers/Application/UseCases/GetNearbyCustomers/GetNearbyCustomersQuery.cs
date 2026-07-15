using System;
using MediatR;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetNearbyCustomers
{
    public sealed record GetNearbyCustomersQuery(
        Guid TenantId,
        Guid? CurrentCollectorId,
        double Latitude,
        double Longitude,
        double? RadiusInMeters = null,
        int Page = 1,
        int PageSize = 10
    ) : IRequest<PagedResult<NearbyCustomerDto>>;

    public sealed record NearbyCustomerDto(
        Guid CustomerId,
        string FullName,
        string NationalId,
        string PhoneNumber,
        string Address,
        double Latitude,
        double Longitude,
        double DistanceInMeters,
        int ActiveLoansCount,
        decimal TotalOutstandingBalance,
        bool IsReservedByMe
    );
}
