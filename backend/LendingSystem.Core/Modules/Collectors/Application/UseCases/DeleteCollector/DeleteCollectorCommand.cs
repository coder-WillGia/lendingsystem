using System;
using MediatR;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.DeleteCollector
{
    public sealed record DeleteCollectorCommand(
        Guid TenantId,
        Guid CollectorId
    ) : IRequest<Result<Unit>>;
}
