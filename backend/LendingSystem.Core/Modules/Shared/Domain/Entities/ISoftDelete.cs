using System;

namespace LendingSystem.Core.Modules.Shared.Domain.Entities
{
    public interface ISoftDelete
    {
        bool IsDeleted { get; }
        DateTime? DeletedAt { get; }
        void Delete();
        void UndoDelete();
    }
}