using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.GetTenants
{
    public sealed class GetTenantDetailQueryHandler : IRequestHandler<GetTenantDetailQuery, TenantDetailDto?>
    {
        private readonly ITenantRepository _tenantRepository;

        public GetTenantDetailQueryHandler(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<TenantDetailDto?> Handle(GetTenantDetailQuery request, CancellationToken cancellationToken)
        {
            return await _tenantRepository.FindDetailWithAdminsAsync(request.TenantId);
        }
    }
}
