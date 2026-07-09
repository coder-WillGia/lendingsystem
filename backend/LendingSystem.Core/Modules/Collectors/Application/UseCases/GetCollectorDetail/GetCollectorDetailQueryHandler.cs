using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.GetCollectorDetail
{
    public sealed class GetCollectorDetailQueryHandler : IRequestHandler<GetCollectorDetailQuery, CollectorDetailDto?>
    {
        private readonly ICollectorRepository _collectorRepository;

        public GetCollectorDetailQueryHandler(ICollectorRepository collectorRepository)
        {
            _collectorRepository = collectorRepository;
        }

        public async Task<CollectorDetailDto?> Handle(GetCollectorDetailQuery request, CancellationToken cancellationToken)
        {
            var collector = await _collectorRepository.GetByIdAndTenantIdAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return null;
            }

            return new CollectorDetailDto(
                Id: collector.Id,
                UserId: collector.UserId,
                FullName: collector.User?.FullName ?? "Sin nombre",
                Email: collector.User?.Email ?? "",
                PhoneNumber: collector.PhoneNumber,
                IsActive: collector.IsActive,
                CreatedAt: collector.CreatedAt
            );
        }
    }
}
