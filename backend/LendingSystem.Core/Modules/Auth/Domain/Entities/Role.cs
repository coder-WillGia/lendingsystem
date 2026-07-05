using System;
using System.Collections.Generic;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class Role : BaseEntity
    {
        public const string CollectorRoleCode = "Collector";
        public const string AdminRoleCode = "Admin";

        public string Name { get; private set; } = null!;
        public string Code => Name; // Technical immutable code alias
        public string Description { get; private set; } = null!;
        public bool IsActive { get; private set; }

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
        }
    }
}