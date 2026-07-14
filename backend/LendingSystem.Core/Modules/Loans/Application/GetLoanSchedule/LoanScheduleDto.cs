using System;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    /// <summary>
    /// Representa la información detallada de un préstamo junto con la lista paginada de sus cuotas de pago.
    /// </summary>
    public sealed record LoanScheduleDto(
        /// <summary>Identificador único del préstamo.</summary>
        Guid LoanId,

        /// <summary>Identificador único del cliente.</summary>
        Guid CustomerId,

        /// <summary>Nombre completo del cliente.</summary>
        string CustomerName,

        /// <summary>Monto de capital original prestado, sin intereses. En soles.</summary>
        decimal PrincipalAmount,

        /// <summary>Monto total a pagar (Capital + Intereses acumulados).</summary>
        decimal TotalDue,

        /// <summary>Monto total pagado o amortizado hasta la fecha. Si es 0, no se ha pagado nada.</summary>
        decimal AmountPaid,

        /// <summary>Saldo pendiente de pago. Equivale a TotalDue - AmountPaid.</summary>
        decimal OutstandingBalance,

        /// <summary>Porcentaje de progreso de pago del préstamo (de 0.00 a 100.00).</summary>
        decimal PaymentPercentage,

        /// <summary>Estado general del préstamo. Valores: "Active", "Completed", "Overdue", "Defaulted".</summary>
        string Status,

        /// <summary>Estructura paginada que contiene los detalles de las cuotas del préstamo.</summary>
        PagedResult<InstallmentDto> Installments
    );
}
