using LendingSystem.Core.Modules.Dashboard.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.Dashboard.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.Dashboard
{
    public static class DashboardModuleConfiguration
    {
        public static IServiceCollection AddDashboardModule(this IServiceCollection services)
        {
            services.AddScoped<IDashboardRepository, DashboardRepository>();
            return services;
        }
    }
}
