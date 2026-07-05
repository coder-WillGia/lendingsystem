using MediatR;
using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RevokeCollectorAppCredential
{
    public sealed record RevokeCollectorAppCredentialCommand(
        Guid TenantId,
        Guid CollectorId
    ) : IRequest<Result<bool>>;
}
