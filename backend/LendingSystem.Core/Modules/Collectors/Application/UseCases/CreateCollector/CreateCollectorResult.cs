using System;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed record CreateCollectorResult(
        Guid CollectorId,
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber,
        string CredentialPlainText,
        string CredentialPrefix
    );
}
