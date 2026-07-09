using System;
using MediatR;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.UpdateCollector
{
    public sealed record UpdateCollectorCommand(
        Guid TenantId,
        Guid CollectorId,
        string FullName,
        string Email,
        string PhoneNumber,
        bool IsActive
    ) : IRequest<Result<UpdateCollectorResult>>;
}
