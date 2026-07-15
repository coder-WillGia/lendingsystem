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
        bool Confirm = false,
        int DurationInMinutes = 30
    ) : IRequest<Result<ReserveCustomerResult>>;

    public sealed record ReserveCustomerResult(
        Guid CustomerId,
        double DistanceInMeters,
        int EstimatedTravelTimeMinutes,
        int ReservationDurationMinutes,
        bool RequiresConfirmation,
        bool IsConfirmed,
        DateTime? ExpiresAt,
        string Message
    );
}
