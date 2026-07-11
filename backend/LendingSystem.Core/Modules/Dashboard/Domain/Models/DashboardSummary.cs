using System;
using System.Collections.Generic;

namespace LendingSystem.Core.Modules.Dashboard.Domain.Models
{
    public record DashboardSummary(
        decimal TotalLentThisMonth,
        int ActiveLoansCount,
        int ActiveCustomersCount,
        int ActiveCollectorsCount,
        IReadOnlyList<TodayPaymentActivity> TodayPayments
    );

    public record TodayPaymentActivity(
        Guid Id,
        string CollectorName,
        string CustomerName,
        decimal AmountPaid,
        DateTime PaidAt
    );
}
