using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.GenerateCollectorAppCredential
{
    public sealed record GenerateCollectorAppCredentialResult(
        Guid CollectorId,
        Guid UserId,
        string CredentialPlainText,
        string CredentialPrefix,
        int CredentialVersion,
        string Status
    );
}
