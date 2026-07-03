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

    public class CashMovement : BaseEntity
    {
        public Guid CollectorId { get; private set; }
        public DateTime Timestamp { get; private set; }
        public CashMovementType Type { get; private set; }
        public Money Amount { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public Guid? AuthorizedById { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected CashMovement() { }

        public CashMovement(Guid collectorId, CashMovementType type, decimal amount, string description, Guid? authorizedById = null)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            Id = Guid.NewGuid();
            CollectorId = collectorId;
            Timestamp = DateTime.UtcNow;
            Type = type;
            Amount = amount;
            Description = description;
            AuthorizedById = authorizedById;
            CreatedAt = DateTime.UtcNow;
        }
    }
}