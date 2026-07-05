using MediatR;
using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.GenerateCollectorAppCredential
{
    public sealed record GenerateCollectorAppCredentialCommand(
        Guid TenantId,
        Guid CollectorId,
        Guid CreatedByUserId,
        string? RotationReason = null
    ) : IRequest<Result<GenerateCollectorAppCredentialResult>>;
}
