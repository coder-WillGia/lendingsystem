using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Dashboard.Domain.Models;
using LendingSystem.Core.Modules.Dashboard.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Dashboard.Application.UseCases.GetDashboardSummary
{
    public sealed class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummary>
    {
        private readonly IDashboardRepository _dashboardRepository;

        public GetDashboardSummaryQueryHandler(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardSummary> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
        {
            return await _dashboardRepository.GetSummaryAsync(request.TenantId, cancellationToken);
        }
    }
}
