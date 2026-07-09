using System;

namespace LendingSystem.Core.Modules.Payments.Application.GetPaymentsHistory
{
    /// <summary>
    /// Representa la información detallada de un pago de cuota registrado.
    /// </summary>
    public sealed record PaymentDetailDto(
        /// <summary>Identificador único del pago en la base de datos.</summary>
        Guid PaymentId,

        /// <summary>Identificador único del préstamo asociado.</summary>
        Guid LoanId,

        /// <summary>Identificador único del cliente.</summary>
        Guid CustomerId,

        /// <summary>Nombre completo del cliente.</summary>
        string CustomerName,

        /// <summary>Identificador único del cobrador o caja que recibió el pago.</summary>
        Guid CollectorId,

        /// <summary>Nombre completo del cobrador o caja receptora.</summary>
        string CollectorName,

        /// <summary>Número secuencial de la cuota pagada. Deducido dinámicamente si aplica.</summary>
        int? InstallmentNumber,

        /// <summary>Monto cobrado en este pago específico. En soles.</summary>
        decimal AmountPaid,

        /// <summary>Fecha y hora exacta en la que se registró el pago.</summary>
        DateTime PaidAt,

        /// <summary>Coordenada geográfica de latitud del dispositivo móvil al momento del cobro.</summary>
        double Latitude,

        /// <summary>Coordenada geográfica de longitud del dispositivo móvil al momento del cobro.</summary>
        double Longitude,

        /// <summary>Dirección física resuelta mediante geocoding inverso a partir de las coordenadas.</summary>
        string? CollectionAddress,

        /// <summary>Comentarios u observaciones del cobro registradas por el cobrador.</summary>
        string? Notes
    );
}
