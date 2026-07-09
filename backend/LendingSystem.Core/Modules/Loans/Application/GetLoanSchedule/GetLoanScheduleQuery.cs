using System;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanSchedule
{
    /// <summary>
    /// Consulta para obtener los detalles del cronograma de un préstamo de forma paginada.
    /// </summary>
    public sealed record GetLoanScheduleQuery(
        /// <summary>Identificador de la empresa (tenant).</summary>
        Guid TenantId,
        /// <summary>Identificador único del préstamo.</summary>
        Guid LoanId,
        /// <summary>Número de página. Por defecto: 1.</summary>
        int Page,
        /// <summary>Tamaño de página. Rango: 1-100. Por defecto: 10.</summary>
        int PageSize
    ) : IRequest<LoanScheduleDto?>;
}
