using System;
using MediatR;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetNearbyCustomers
{
    /// <summary>
    /// Consulta para buscar clientes cercanos con su paginación y orden de cercanía.
    /// </summary>
    public sealed record GetNearbyCustomersQuery(
        Guid TenantId,
        Guid? CurrentCollectorId,
        double Latitude,
        double Longitude,
        double? RadiusInMeters = null,
        int Page = 1,
        int PageSize = 10
    ) : IRequest<PagedResult<NearbyCustomerDto>>;

    /// <summary>
    /// Objeto de transferencia de datos para un cliente cercano, con datos consolidados de cobranza en ruta.
    /// </summary>
    public sealed record NearbyCustomerDto(
        Guid CustomerId,
        string FullName,
        string NationalId,
        string PhoneNumber,
        string Address,
        double Latitude,
        double Longitude,
        double DistanceInMeters,
        int ActiveLoansCount,
        decimal TotalOutstandingBalance,
        bool IsReservedByMe,
        /// <summary>
        /// Indica si el cobrador tiene permitido registrar un cobro (está en ruta y a menos de 100m o tiene permiso remoto).
        /// </summary>
        bool CanCollectPayment,
        /// <summary>
        /// Indica si el cobrador está en ruta pero a más de 100m, requiriendo solicitar permiso especial.
        /// </summary>
        bool RequiresRemotePaymentOverride
    );
}
