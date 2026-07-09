using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Domain.Entities;

namespace LendingSystem.Core.Modules.Payments.Domain.Repositories
{
    public sealed record PaymentDetailResultDto(
        Guid PaymentId,
        Guid LoanId,
        Guid CustomerId,
        string CustomerName,
        Guid CollectorId,
        string CollectorName,
        decimal AmountPaid,
        DateTime PaidAt,
        double Latitude,
        double Longitude,
        string? CollectionAddress,
        string? Notes
    );

    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment, CancellationToken cancellationToken = default);
        Task<(List<PaymentDetailResultDto> Items, int TotalCount)> SearchDetailedPaymentsAsync(
            Guid tenantId,
            Guid? loanId,
            Guid? customerId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}