using System;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class RoleAssignment
    {
        public Guid SourceRoleId { get; private set; }
        public virtual Role SourceRole { get; private set; } = null!;

        public Guid TargetRoleId { get; private set; }
        public virtual Role TargetRole { get; private set; } = null!;

        protected RoleAssignment() { }

        public RoleAssignment(Guid sourceRoleId, Guid targetRoleId)
        {
            if (sourceRoleId == Guid.Empty)
                throw new ArgumentException("Source Role ID cannot be empty.", nameof(sourceRoleId));
            if (targetRoleId == Guid.Empty)
                throw new ArgumentException("Target Role ID cannot be empty.", nameof(targetRoleId));

            SourceRoleId = sourceRoleId;
            TargetRoleId = targetRoleId;
        }
    }
}
