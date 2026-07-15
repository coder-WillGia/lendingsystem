using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.CashMovements.Domain.Entities
{
    /// <summary>
    /// Configuración del monto de apertura predeterminado de caja por empresa (tenant).
    /// Existe una única fila por tenant (índice único en tenant_id).
    /// </summary>
    public class CashBoxSettings : BaseEntity
    {
        /// <summary>Identificador del tenant al que pertenece esta configuración.</summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Monto en efectivo que se asignará automáticamente al abrir la caja
        /// de cualquier cobrador nuevo o al aperturar manualmente sin especificar monto.
        /// </summary>
        public decimal DefaultOpeningAmount { get; private set; }

        /// <summary>Último usuario administrador que modificó la configuración.</summary>
        public Guid? UpdatedByUserId { get; private set; }

        /// <summary>Constructor requerido por EF Core.</summary>
        protected CashBoxSettings() { }

        /// <summary>Crea una nueva configuración de caja para un tenant.</summary>
        public CashBoxSettings(Guid tenantId, decimal defaultOpeningAmount = 500m, Guid? updatedByUserId = null)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("TenantId no puede estar vacío.", nameof(tenantId));
            if (defaultOpeningAmount < 0)
                throw new ArgumentException("El monto de apertura predeterminado no puede ser negativo.", nameof(defaultOpeningAmount));

            TenantId = tenantId;
            DefaultOpeningAmount = defaultOpeningAmount;
            UpdatedByUserId = updatedByUserId;
        }

        /// <summary>Actualiza el monto de apertura predeterminado.</summary>
        public void UpdateAmount(decimal newAmount, Guid updatedByUserId)
        {
            if (newAmount < 0)
                throw new ArgumentException("El monto de apertura predeterminado no puede ser negativo.", nameof(newAmount));

            DefaultOpeningAmount = newAmount;
            UpdatedByUserId = updatedByUserId;
            UpdateModifiedDate();
        }
    }
}
