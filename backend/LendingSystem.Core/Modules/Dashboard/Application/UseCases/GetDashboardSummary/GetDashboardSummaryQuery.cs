using System;
using MediatR;
using LendingSystem.Core.Modules.Dashboard.Domain.Models;

namespace LendingSystem.Core.Modules.Dashboard.Application.UseCases.GetDashboardSummary
{
    public record GetDashboardSummaryQuery(Guid TenantId) : IRequest<DashboardSummary>;
}
