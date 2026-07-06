using System;
using MediatR;

namespace LendingSystem.Core.Modules.Payments.Application.ProcessPayment
{
    public record ProcessPaymentCommand(
        Guid LoanId,
        Guid? CollectorId,
        Guid CurrentUserId,
        int InstallmentNumber,
        double Latitude,
        double Longitude,
        string? CollectionAddress,
        string? Notes
    ) : IRequest;
}