using System;
using System.Collections.Generic;
using MediatR;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors
{
    public sealed record GetTenantCollectorsQuery(Guid TenantId) : IRequest<List<CollectorListItemDto>>;

    public sealed record CollectorListItemDto(
        Guid CollectorId,
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber,
        bool IsActive
    );
}
