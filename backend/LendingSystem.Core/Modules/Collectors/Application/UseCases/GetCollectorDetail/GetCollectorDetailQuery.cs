using System;
using MediatR;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetCollectorDetail
{
    public sealed record GetCollectorDetailQuery(
        Guid TenantId,
        Guid CollectorId
    ) : IRequest<CollectorDetailDto?>;
}
