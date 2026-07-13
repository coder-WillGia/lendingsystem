using System;
using System.ComponentModel.DataAnnotations;

namespace LendingSystem.Frontend.Models.Requests
{
    public sealed class SimulateLoanRequest
    {
        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El monto debe ser mayor a 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Selecciona una configuración de préstamo.")]
        public string LoanConfigId { get; set; } = string.Empty;

        public DateOnly FirstPaymentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public bool ExcludeSundays { get; set; } = true;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;

        [Required]
        public string AdjustmentPosition { get; set; } = "last";
    }

    public sealed class CreateLoanRequest
    {
        [Required]
        public string CustomerId { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El monto debe ser mayor a 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Selecciona una configuración de préstamo.")]
        public string LoanConfigId { get; set; } = string.Empty;

        public DateOnly FirstPaymentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public bool ExcludeSundays { get; set; } = true;

        [Required]
        public string AdjustmentPosition { get; set; } = "last";

        public bool ForceDuplicate { get; set; }
    }

    public sealed class SearchPaymentsRequest
    {
        public string? LoanId { get; set; }
        public string? CustomerId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public sealed class ProcessPaymentRequest
    {
        public Guid LoanId { get; set; }
        public int InstallmentNumber { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Notes { get; set; }
    }
}
