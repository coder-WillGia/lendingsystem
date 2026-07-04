using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public string BusinessName { get; private set; } = null!;
        public string Ruc { get; private set; } = null!;
        public bool IsActive { get; private set; }

        protected Tenant() { }

        public Tenant(Guid id, string name, string businessName, string ruc)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tenant name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(businessName))
                throw new ArgumentException("Business name cannot be empty.", nameof(businessName));
            if (string.IsNullOrWhiteSpace(ruc))
                throw new ArgumentException("RUC cannot be empty.", nameof(ruc));

            Id = id;
            Name = name;
            BusinessName = businessName;
            Ruc = ruc;
            IsActive = true;
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
    }
}