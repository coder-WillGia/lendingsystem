using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.CashMovements.Persistence
{
    /// <summary>
    /// Implementación EF Core del repositorio de configuración de apertura de caja.
    /// </summary>
    public sealed class CashBoxSettingsRepository : ICashBoxSettingsRepository
    {
        private readonly ApplicationDbContext _db;

        public CashBoxSettingsRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <inheritdoc />
        public async Task<CashBoxSettings?> GetByTenantIdAsync(Guid tenantId, CancellationToken ct)
        {
            return await _db.CashBoxSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.TenantId == tenantId, ct);
        }

        /// <inheritdoc />
        public void AddCashSession(CollectorCashSession session)
        {
            _db.CollectorCashSessions.Add(session);
        }
    }
}
