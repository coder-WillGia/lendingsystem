using System;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    /// <summary>
    /// Representa los detalles individuales de una cuota de préstamo.
    /// </summary>
    public sealed record InstallmentDto(
        /// <summary>Identificador único de la cuota.</summary>
        Guid Id,

        /// <summary>Número secuencial de la cuota dentro del préstamo (ej: 1, 2, 3...).</summary>
        int InstallmentNumber,

        /// <summary>Fecha límite en la que debe pagarse esta cuota. Formato: YYYY-MM-DD.</summary>
        DateOnly DueDate,

        /// <summary>Monto total asignado a esta cuota. En soles.</summary>
        decimal Amount,

        /// <summary>Monto ya amortizado o pagado para esta cuota específica. En soles. Si no tiene pagos es 0.00.</summary>
        decimal PaidAmount,

        /// <summary>Estado de pago de la cuota. Valores: "Pending" (Pendiente), "Paid" (Pagado), "Overdue" (Vencido).</summary>
        string Status,

        /// <summary>Fecha y hora en que se completó el pago total de esta cuota, o null si aún no se ha pagado.</summary>
        DateTime? PaidAt
    );
}
