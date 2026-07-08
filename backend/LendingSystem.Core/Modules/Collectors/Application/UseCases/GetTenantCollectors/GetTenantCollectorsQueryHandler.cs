using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetTenantCollectors
{
    public sealed class GetTenantCollectorsQueryHandler : IRequestHandler<GetTenantCollectorsQuery, List<CollectorListItemDto>>
    {
        private readonly ICollectorRepository _collectorRepository;

        public GetTenantCollectorsQueryHandler(ICollectorRepository collectorRepository)
        {
            _collectorRepository = collectorRepository;
        }

        public async Task<List<CollectorListItemDto>> Handle(GetTenantCollectorsQuery request, CancellationToken cancellationToken)
        {
            return await _collectorRepository.GetCollectorsByTenantIdAsync(request.TenantId, cancellationToken);
        }
    }
}
