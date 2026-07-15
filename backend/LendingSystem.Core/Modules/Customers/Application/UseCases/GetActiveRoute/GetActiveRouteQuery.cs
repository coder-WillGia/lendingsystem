using System;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetActiveRoute
{
    /// <summary>
    /// Consulta para obtener los detalles de la ruta activa y cliente bloqueado de un cobrador.
    /// Admite coordenadas opcionales del colector para aplicar extensión por cercanía (Keep-Alive de 100m).
    /// </summary>
    public sealed record GetActiveRouteQuery(
        /// <summary>
        /// ID del Tenant (Empresa).
        /// </summary>
        Guid TenantId,

        /// <summary>
        /// ID de la cuenta del cobrador.
        /// </summary>
        Guid CollectorId,

        /// <summary>
        /// Latitud actual del cobrador (Opcional, para validación de cercanía).
        /// </summary>
        double? CollectorLatitude = null,

        /// <summary>
        /// Longitud actual del cobrador (Opcional, para validación de cercanía).
        /// </summary>
        double? CollectorLongitude = null
    ) : IRequest<Result<ActiveRouteDto?>>;

    /// <summary>
    /// Objeto de transferencia de datos con toda la información consolidada para la pantalla de inicio del celular.
    /// </summary>
    public sealed record ActiveRouteDto(
        /// <summary>
        /// ID del cliente reservado.
        /// </summary>
        Guid CustomerId,

        /// <summary>
        /// Nombre completo del cliente.
        /// </summary>
        string FullName,

        /// <summary>
        /// Teléfono de contacto.
        /// </summary>
        string? PhoneNumber,

        /// <summary>
        /// Dirección física.
        /// </summary>
        string Address,

        /// <summary>
        /// Coordenadas de latitud.
        /// </summary>
        double Latitude,

        /// <summary>
        /// Coordenadas de longitud.
        /// </summary>
        double Longitude,

        /// <summary>
        /// Fecha/Hora de expiración (UTC).
        /// </summary>
        DateTime ExpiresAt,

        /// <summary>
        /// Minutos restantes de exclusividad de la ruta.
        /// </summary>
        int RemainingMinutes,

        /// <summary>
        /// Préstamos activos que adeuda el cliente.
        /// </summary>
        int ActiveLoansCount,

        /// <summary>
        /// Saldo total pendiente del cliente.
        /// </summary>
        decimal TotalOutstandingBalance,

        /// <summary>
        /// Indica si el cobrador tiene permitido registrar un cobro (está a menos de 100m o tiene permiso remoto).
        /// </summary>
        bool CanCollectPayment,

        /// <summary>
        /// Indica si el cobrador está a más de 100m, requiriendo solicitar permiso especial.
        /// </summary>
        bool RequiresRemotePaymentOverride
    );
}
