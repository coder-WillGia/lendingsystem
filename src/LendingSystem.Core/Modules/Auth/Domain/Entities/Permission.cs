using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public string Code { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected Permission() { }

        public Permission(Guid id, string code, string description = "")
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Permission code cannot be empty.", nameof(code));

            Id = id;
            Code = code;
            Description = description;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
    }
}