using System;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetCollectorDetail
{
    public sealed record CollectorDetailDto(
        Guid Id,
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber,
        bool IsActive,
        DateTime CreatedAt
    );
}
