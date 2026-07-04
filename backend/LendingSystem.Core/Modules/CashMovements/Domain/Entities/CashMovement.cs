using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.CashMovements.Domain.Entities
{
    public enum CashMovementType
    {
        Inflow,
        Outflow
    }

    public class CashMovement : BaseEntity, ISoftDelete
    {
        public Guid TenantId { get; private set; }
        public Guid CollectorId { get; private set; }
        public DateTime Timestamp { get; private set; }
        public CashMovementType Type { get; private set; }
        public Money Amount { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public Guid? AuthorizedById { get; private set; }

        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        protected CashMovement() { }

        public CashMovement(Guid tenantId, Guid collectorId, CashMovementType type, decimal amount, string description, Guid? authorizedById = null)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            TenantId = tenantId;
            CollectorId = collectorId;
            Timestamp = DateTime.UtcNow;
            Type = type;
            Amount = amount;
            Description = description;
            AuthorizedById = authorizedById;
        }

        public void Delete()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }

        public void UndoDelete()
        {
            IsDeleted = false;
            DeletedAt = null;
        }
    }
}