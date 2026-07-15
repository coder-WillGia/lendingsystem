using System;

namespace LendingSystem.Core.Modules.Customers.Application.Ports
{
    /// <summary>
    /// Detalles de la ruta activa y bloqueo de un cliente por parte de un cobrador.
    /// </summary>
    public sealed class ActiveRouteDetail
    {
        /// <summary>
        /// Identificador único del cliente.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Nombre completo del cliente.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Número telefónico de contacto del cliente.
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Dirección registrada del cliente.
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Coordenada de latitud del domicilio del cliente.
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Coordenada de longitud del domicilio del cliente.
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Fecha y hora UTC en la que expira la reserva.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Cantidad de préstamos activos (Active o Overdue) del cliente.
        /// </summary>
        public int ActiveLoansCount { get; set; }

        /// <summary>
        /// Saldo total pendiente de pago de los préstamos del cliente.
        /// </summary>
        public decimal TotalOutstandingBalance { get; set; }
    }
}
