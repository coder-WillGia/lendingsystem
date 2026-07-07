using MediatR;
using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RestoreCollectorAppCredential
{
    public sealed record RestoreCollectorAppCredentialCommand(
        Guid TenantId,
        Guid CollectorId
    ) : IRequest<Result<RestoreCollectorAppCredentialResult>>
    {
        public Guid? RestoredByUserId { get; init; }
    }
}
