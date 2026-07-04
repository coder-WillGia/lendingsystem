using System;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class UserRole
    {
        public Guid UserId { get; private set; }
        public virtual User User { get; private set; } = null!;

        public Guid RoleId { get; private set; }
        public virtual Role Role { get; private set; } = null!;

        protected UserRole() { }

        public UserRole(Guid userId, Guid roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }
    }
}