using System;

namespace LendingSystem.Core.Modules.Shared.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.CreateVersion7();
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }

        public void UpdateModifiedDate()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}