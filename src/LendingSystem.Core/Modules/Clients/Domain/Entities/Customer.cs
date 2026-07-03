using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.Clients.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public string Address { get; private set; } = null!;
        public string BusinessName { get; private set; } = null!;
        public string NationalId { get; private set; } = null!;
        public Location Location { get; private set; } = null!;
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected Customer() { }

        public Customer(string name, string phoneNumber, string address, string businessName, string nationalId, Location location)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("National ID cannot be empty.", nameof(nationalId));

            Id = Guid.NewGuid();
            Name = name;
            PhoneNumber = phoneNumber;
            Address = address;
            BusinessName = businessName;
            Location = location ?? throw new ArgumentNullException(nameof(location));
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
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
        }
    }
}