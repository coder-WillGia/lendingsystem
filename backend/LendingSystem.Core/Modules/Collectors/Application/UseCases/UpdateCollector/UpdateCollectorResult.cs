using System;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.UpdateCollector
{
    public sealed record UpdateCollectorResult(
        Guid Id,
        string FullName,
        string Email,
        string PhoneNumber,
        bool IsActive
    );
}
