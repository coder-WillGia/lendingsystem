using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RestoreCollectorAppCredential
{
    public sealed record RestoreCollectorAppCredentialResult(
        string Message,
        Guid CollectorId,
        Guid UserId,
        string Status,
        DateTime RestoredAt
    );
}
