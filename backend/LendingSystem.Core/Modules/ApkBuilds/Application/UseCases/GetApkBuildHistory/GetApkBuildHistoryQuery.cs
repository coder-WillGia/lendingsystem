using System;
using MediatR;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkBuildHistory
{
    /// <summary>
    /// Consulta paginada para obtener el historial completo de compilaciones de APK solicitadas para un cobrador.
    /// </summary>
    public sealed class GetApkBuildHistoryQuery : IRequest<Result<PagedResult<ApkBuildHistoryItemDto>>>
    {
        /// <summary>
        /// Obtiene el identificador único del Tenant (inquilino) del administrador que realiza la consulta.
        /// </summary>
        public Guid TenantId { get; }

        /// <summary>
        /// Obtiene el identificador único del cobrador.
        /// </summary>
        public Guid CollectorId { get; }

        /// <summary>
        /// Número de página de la consulta (basado en índice 1).
        /// </summary>
        public int PageNumber { get; }

        /// <summary>
        /// Cantidad máxima de registros a devolver por página.
        /// </summary>
        public int PageSize { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la consulta GetApkBuildHistoryQuery.
        /// </summary>
        /// <param name="tenantId">Identificador del inquilino (Tenant).</param>
        /// <param name="collectorId">Identificador del cobrador.</param>
        /// <param name="pageNumber">Número de página actual.</param>
        /// <param name="pageSize">Tamaño de la página.</param>
        public GetApkBuildHistoryQuery(Guid tenantId, Guid collectorId, int pageNumber, int pageSize)
        {
            TenantId = tenantId;
            CollectorId = collectorId;
            PageNumber = pageNumber < 1 ? 1 : pageNumber;
            PageSize = pageSize < 1 ? 10 : pageSize;
        }
    }
}
