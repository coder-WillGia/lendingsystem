using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Collectors.Domain.Entities
{
    public class Collector : BaseEntity
    {
        public Guid UserId { get; private set; }
        public virtual User User { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected Collector() { }

        public Collector(Guid userId, string phoneNumber)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number cannot be empty.", nameof(phoneNumber));

            Id = Guid.NewGuid();
            UserId = userId;
            PhoneNumber = phoneNumber;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
    }
}