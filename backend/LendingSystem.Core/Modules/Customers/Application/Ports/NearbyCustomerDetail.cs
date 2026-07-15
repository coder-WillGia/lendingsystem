using System;

namespace LendingSystem.Core.Modules.Customers.Application.Ports
{
    public sealed record NearbyCustomerDetail(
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
