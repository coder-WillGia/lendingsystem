using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;

namespace LendingSystem.Core.Modules.CashMovements.Domain.Repositories
{
    /// <summary>
    /// Contrato de repositorio para la configuración de apertura de caja por tenant.
    /// </summary>
    public interface ICashBoxSettingsRepository
    {
        /// <summary>
        /// Obtiene la configuración de caja del tenant especificado.
        /// Retorna null si aún no ha sido configurada.
        /// </summary>
        Task<CashBoxSettings?> GetByTenantIdAsync(Guid tenantId, CancellationToken ct);

        /// <summary>
        /// Registra una nueva sesión de caja de cobrador en el repositorio.
        /// El guardado se efectúa al hacer Commit en el UnitOfWork.
        /// </summary>
        void AddCashSession(CollectorCashSession session);
    }
}
