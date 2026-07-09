using System;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetActiveApk
{
    /// <summary>
    /// Consulta para obtener la información de la compilación de APK activa y vigente de un cobrador.
    /// </summary>
    public sealed class GetActiveApkQuery : IRequest<Result<ActiveApkDto?>>
    {
        /// <summary>
        /// Obtiene el identificador único del Tenant (inquilino) del administrador que realiza la consulta.
        /// </summary>
        public Guid TenantId { get; }

        /// <summary>
        /// Obtiene el identificador único del cobrador al cual pertenece la APK.
        /// </summary>
        public Guid CollectorId { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la consulta GetActiveApkQuery.
        /// </summary>
        /// <param name="tenantId">Identificador del inquilino (Tenant).</param>
        /// <param name="collectorId">Identificador del cobrador.</param>
        public GetActiveApkQuery(Guid tenantId, Guid collectorId)
        {
            TenantId = tenantId;
            CollectorId = collectorId;
        }
    }
}
