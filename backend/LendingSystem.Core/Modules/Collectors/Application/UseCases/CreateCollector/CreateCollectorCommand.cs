using MediatR;
using System;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed record CreateCollectorCommand(
        Guid TenantId,
        string FullName,
        string Email,
        string PhoneNumber,
        Guid CreatedByUserId
    ) : IRequest<Result<CreateCollectorResult>>;
}
