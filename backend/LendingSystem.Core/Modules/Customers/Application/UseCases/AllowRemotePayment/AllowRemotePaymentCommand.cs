using System;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.AllowRemotePayment
{
    /// <summary>
    /// Comando para habilitar el permiso de cobro remoto (exención de 100m)
    /// y extender el tiempo de la ruta activa de un cobrador.
    /// </summary>
    public sealed record AllowRemotePaymentCommand(
        /// <summary>
        /// ID del Tenant (Empresa).
        /// </summary>
        Guid TenantId,

        /// <summary>
        /// ID del cliente de la ruta.
        /// </summary>
        Guid CustomerId,

        /// <summary>
        /// ID del cobrador solicitante.
        /// </summary>
        Guid CollectorId
    ) : IRequest<Result<bool>>;
}
