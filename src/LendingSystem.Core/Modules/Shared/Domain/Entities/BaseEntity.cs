using System;

namespace LendingSystem.Core.Modules.Shared.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; }
    }
}