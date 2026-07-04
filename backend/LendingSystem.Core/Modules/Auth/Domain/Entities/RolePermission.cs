using System;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class RolePermission
    {
        public Guid RoleId { get; private set; }
        public virtual Role Role { get; private set; } = null!;

        public Guid PermissionId { get; private set; }
        public virtual Permission Permission { get; private set; } = null!;

        protected RolePermission() { }

        public RolePermission(Guid roleId, Guid permissionId)
        {
            RoleId = roleId;
            PermissionId = permissionId;
        }
    }
}