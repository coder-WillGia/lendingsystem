using System;
using System.Collections.Generic;
using MediatR;

using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors
{
    public sealed record GetTenantCollectorsQuery(
        Guid TenantId,
        int Page = 1,
        int PageSize = 10
    ) : IRequest<PagedResult<CollectorListItemDto>>;

    public sealed record CollectorListItemDto(
        Guid CollectorId,
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber,
        bool IsActive
    );
}
