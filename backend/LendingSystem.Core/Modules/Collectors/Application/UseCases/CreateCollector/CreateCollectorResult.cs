using System;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed record CreateCollectorResult(
        CollectorDto Collector
    );

    public sealed record CollectorDto(
        Guid Id,
        Guid UserId,
        Guid TenantId,
        string FullName,
        string Email,
        string PhoneNumber,
        string Role,
        string Status,
        DateTime CreatedAt,
        string PasswordHash,
        Guid? SessionId
    );
}
