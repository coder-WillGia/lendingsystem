using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using MediatR;

using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors
{
    public sealed class GetTenantCollectorsQueryHandler : IRequestHandler<GetTenantCollectorsQuery, PagedResult<CollectorListItemDto>>
    {
        private readonly ICollectorRepository _collectorRepository;

        public GetTenantCollectorsQueryHandler(ICollectorRepository collectorRepository)
        {
            _collectorRepository = collectorRepository;
        }

        public async Task<PagedResult<CollectorListItemDto>> Handle(GetTenantCollectorsQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (items, totalCount) = await _collectorRepository.GetCollectorsByTenantIdPagedAsync(request.TenantId, page, pageSize, cancellationToken);

            return PagedResult<CollectorListItemDto>.Create(items, totalCount, page, pageSize);
        }
    }
}
