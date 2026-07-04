using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.GetTenants
{
    public sealed class GetTenantsWithAdminsQueryHandler : IRequestHandler<GetTenantsWithAdminsQuery, List<TenantWithAdminDto>>
    {
        private readonly ITenantRepository _tenantRepository;

        public GetTenantsWithAdminsQueryHandler(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<List<TenantWithAdminDto>> Handle(GetTenantsWithAdminsQuery request, CancellationToken cancellationToken)
        {
            return await _tenantRepository.FindAllWithAdminsAsync();
        }
    }
}
