using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Collectors.Domain.Entities
{
    public class Collector : BaseEntity, ISoftDelete
    {
        public Guid TenantId { get; private set; }
        public Guid UserId { get; private set; }
        public virtual User User { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public bool IsActive { get; private set; }
        public bool IsOfficeBox { get; private set; }

        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        protected Collector() { }

        public Collector(Guid tenantId, Guid userId, string phoneNumber, bool isOfficeBox = false)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number cannot be empty.", nameof(phoneNumber));

            TenantId = tenantId;
            UserId = userId;
            PhoneNumber = phoneNumber;
            IsActive = true;
            IsOfficeBox = isOfficeBox;
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;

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