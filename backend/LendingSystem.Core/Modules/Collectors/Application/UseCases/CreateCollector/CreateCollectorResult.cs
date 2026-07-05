using System;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed record CreateCollectorResult(
        CollectorDto Collector,
        CredentialDto Credential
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

    public sealed record CredentialDto(
        string Value,
        string Prefix,
        int Version,
        string Status,
        string Hash
    );
}
