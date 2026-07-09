using System;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Payments.Application.GetPaymentsHistory
{
    /// <summary>
    /// Query para obtener el historial detallado de pagos de forma paginada con filtros opcionales.
    /// </summary>
    public sealed record GetPaymentsHistoryQuery(
        /// <summary>Identificador del tenant activo.</summary>
        Guid TenantId,

        /// <summary>Filtro opcional para obtener pagos de un préstamo específico.</summary>
        Guid? LoanId,

        /// <summary>Filtro opcional para obtener pagos de un cliente específico.</summary>
        Guid? CustomerId,

        /// <summary>Número de página. Por defecto: 1.</summary>
        int Page,

        /// <summary>Cantidad de registros por página. Por defecto: 10.</summary>
        int PageSize
    ) : IRequest<PagedResult<PaymentDetailDto>>;
}
