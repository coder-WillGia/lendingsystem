using System;
using LendingSystem.Frontend.Models.Responses;

namespace LendingSystem.Frontend.Models.Responses
{
    public sealed class LoanConfigurationResponse
    {
        public Guid Id { get; set; }
        public int TermInDays { get; set; }
        public decimal InterestRate { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class TenantLoanResponse
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerNationalId { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public decimal TotalToPay { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal OutstandingBalance { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateOnly DueDate { get; set; }
        public int TotalInstallments { get; set; }
    }

    public sealed class SimulateLoanResponse
    {
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int TermInDays { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal TotalDue { get; set; }
        public decimal InstallmentBaseAmount { get; set; }
        public int TotalInstallments { get; set; }
        public DateOnly FirstPaymentDate { get; set; }
        public DateOnly LastPaymentDate { get; set; }
        public bool ExcludeSundays { get; set; }
        public bool HasAdjustment { get; set; }
        public int AdjustedInstallmentNumber { get; set; }
        public decimal AdjustedInstallmentAmount { get; set; }
        public PagedResponse<SimulatedInstallmentResponse> Installments { get; set; } = new();
    }

    public sealed class SimulatedInstallmentResponse
    {
        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal Amount { get; set; }
    }

    public sealed class LoanScheduleResponse
    {
        public Guid LoanId { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal PrincipalAmount { get; set; }
        public decimal TotalDue { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal PaymentPercentage { get; set; }
        public decimal InstallmentBaseAmount { get; set; }
        public bool HasAdjustment { get; set; }
        public int AdjustedInstallmentNumber { get; set; }
        public decimal AdjustedInstallmentAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public PagedResponse<LoanInstallmentResponse> Installments { get; set; } = new();
    }

    public sealed class LoanInstallmentResponse
    {
        public Guid Id { get; set; }
        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
    }

    public sealed class PaymentHistoryItemResponse
    {
        public Guid PaymentId { get; set; }
        public Guid LoanId { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public Guid CollectorId { get; set; }
        public string CollectorName { get; set; } = string.Empty;
        public int? InstallmentNumber { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaidAt { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? CollectionAddress { get; set; }
        public string? Notes { get; set; }
    }

    public sealed class BrowserGeolocationResult
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public sealed class WarningResponse
    {
        public bool IsWarning { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
