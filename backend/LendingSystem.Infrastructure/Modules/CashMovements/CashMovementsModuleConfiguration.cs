using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.CashMovements.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.CashMovements
{
    public static class CashMovementsModuleConfiguration
    {
        public static IServiceCollection AddCashMovementsModule(this IServiceCollection services)
        {
            services.AddScoped<ICashMovementRepository, CashMovementRepository>();
            services.AddScoped<ICashBoxSettingsRepository, CashBoxSettingsRepository>();
            return services;
        }
    }
}
