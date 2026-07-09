using System;
using LendingSystem.Core.Modules.Customers.Domain.ValueObjects;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Customers.Domain
{
    public class Customer : BaseEntity, ISoftDelete
    {
        public Guid TenantId { get; private set; }
        public string Name { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public string Address { get; private set; } = null!;
        public string? BusinessName { get; private set; }
        public string NationalId { get; private set; } = null!;
        public CustomerLocation? Location { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        protected Customer() { }

        public Customer(Guid tenantId, string name, string phoneNumber, string address, string? businessName, string nationalId, CustomerLocation? location)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number cannot be empty.", nameof(phoneNumber));
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be empty.", nameof(address));
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("National ID cannot be empty.", nameof(nationalId));

            TenantId = tenantId;
            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            BusinessName = businessName;
            NationalId = nationalId;
            Location = location;
            IsActive = true;
        }

        public void UpdateInfo(string name, string phoneNumber, string address, string? businessName, string nationalId, CustomerLocation? location)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number cannot be empty.", nameof(phoneNumber));
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be empty.", nameof(address));
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("National ID cannot be empty.", nameof(nationalId));

            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            BusinessName = businessName;
            NationalId = nationalId;
            Location = location;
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
