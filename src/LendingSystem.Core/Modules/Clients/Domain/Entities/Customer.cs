using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.Clients.Domain.Entities
{
    public class Customer : BaseEntity, ISoftDelete
    {
        public Guid TenantId { get; private set; }
        public string Name { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public string Address { get; private set; } = null!;
        public string BusinessName { get; private set; } = null!;
        public string NationalId { get; private set; } = null!;
        public Location Location { get; private set; } = null!;
        public bool IsActive { get; private set; }
        
        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        protected Customer() { }

        public Customer(Guid tenantId, string name, string phoneNumber, string address, string businessName, string nationalId, Location location)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("National ID cannot be empty.", nameof(nationalId));

            TenantId = tenantId;
            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            BusinessName = businessName;
            Location = location ?? throw new ArgumentNullException(nameof(location));
            IsActive = true;
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;

        public void UpdateDetails(string name, string phoneNumber, string address, string businessName, Location location)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            BusinessName = businessName;
            Location = location;
            UpdateModifiedDate();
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