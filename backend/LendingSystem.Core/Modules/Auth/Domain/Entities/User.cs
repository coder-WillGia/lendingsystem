using System;
using System.Collections.Generic;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class User : BaseEntity, ISoftDelete
    {
        public Guid? TenantId { get; private set; }
        public string FullName { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public bool IsActive { get; private set; }

        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        private readonly List<UserRole> _userRoles = new();
        public virtual IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

        protected User() { }

        public User(Guid id, Guid? tenantId, string fullName, string email, string passwordHash)
        {
            if (tenantId.HasValue && tenantId.Value == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name cannot be empty.", nameof(fullName));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.", nameof(email));
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));

            Id = id;
            TenantId = tenantId;
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            IsActive = true;
        }

        public void UpdateProfile(string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name cannot be empty.", nameof(fullName));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.", nameof(email));

            FullName = fullName;
            Email = email;
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;

        public void AssignRole(Guid roleId)
        {
            if (roleId == Guid.Empty)
                throw new ArgumentException("Role ID cannot be empty.", nameof(roleId));
            _userRoles.Add(new UserRole(Id, roleId));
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