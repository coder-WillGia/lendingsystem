using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RevokeCollectorAppCredential
{
    public sealed record RevokeCollectorAppCredentialResult(
        string Message,
        Guid CollectorId,
        Guid UserId,
        string Status,
        DateTime RevokedAt
    );
}
