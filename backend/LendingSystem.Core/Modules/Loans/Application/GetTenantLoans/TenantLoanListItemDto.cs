using System;

namespace LendingSystem.Core.Modules.Loans.Application.GetTenantLoans
{
    /// <summary>
    /// Resumen de un préstamo en el listado del tenant. Incluye montos clave y estado actual.
    /// </summary>
    public sealed record TenantLoanListItemDto(
        /// <summary>Identificador único del préstamo.</summary>
        Guid Id,

        /// <summary>Identificador del cliente al que pertenece el préstamo.</summary>
        Guid CustomerId,

        /// <summary>Nombre completo del cliente.</summary>
        string CustomerName,

        /// <summary>Documento de identidad (DNI/RUC) del cliente.</summary>
        string CustomerNationalId,

        /// <summary>Monto de capital original prestado, sin intereses. En soles.</summary>
        decimal PrincipalAmount,

        /// <summary>Tasa de interés aplicada al préstamo, expresada como porcentaje. Ejemplo: 22.40 representa 22.40%.</summary>
        decimal InterestRate,

        /// <summary>Monto total a pagar por el cliente: capital + intereses.</summary>
        decimal TotalToPay,

        /// <summary>Monto total ya pagado por el cliente hasta la fecha. Si es 0, no ha realizado ningún pago aún.</summary>
        decimal AmountPaid,

        /// <summary>Saldo pendiente de pago. Equivale a TotalToPay - AmountPaid.</summary>
        decimal OutstandingBalance,

        /// <summary>
        /// Estado actual del préstamo.
        /// Valores posibles: "Active" (vigente), "Completed" (saldado), "Overdue" (vencido), "Defaulted" (en mora).
        /// </summary>
        string Status,

        /// <summary>Fecha y hora en que se originó el préstamo.</summary>
        DateTime StartDate,

        /// <summary>Fecha límite del último pago del cronograma.</summary>
        DateOnly DueDate,

        /// <summary>Número total de cuotas del cronograma de pagos.</summary>
        int TotalInstallments
    );
}
