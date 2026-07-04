using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class RbacRoute : BaseEntity
    {
        public string Path { get; private set; } = null!;
        public string Name { get; private set; } = null!;
        public bool IsLanding { get; private set; }
        public Guid PermissionId { get; private set; }
        
        // Navigation property (EF Core)
        public Permission Permission { get; private set; } = null!;

        protected RbacRoute() { }

        public RbacRoute(Guid id, string path, string name, bool isLanding, Guid permissionId)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Route path cannot be empty.", nameof(path));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Route name cannot be empty.", nameof(name));

            Id = id;
            Path = path;
            Name = name;
            IsLanding = isLanding;
            PermissionId = permissionId;
        }
    }
}
