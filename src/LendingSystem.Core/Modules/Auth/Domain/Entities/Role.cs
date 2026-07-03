using System;
using System.Collections.Generic;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class Role : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<RolePermission> _rolePermissions = new();
        public virtual IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();

        protected Role() { }

        public Role(Guid id, string name, string description = "")
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Role name cannot be empty.", nameof(name));

            Id = id;
            Name = name;
            Description = description;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
    }
}