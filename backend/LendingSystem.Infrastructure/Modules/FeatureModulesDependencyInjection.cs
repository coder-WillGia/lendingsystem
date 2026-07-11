using LendingSystem.Infrastructure.Modules.Auth;
using LendingSystem.Infrastructure.Modules.CashMovements;
using LendingSystem.Infrastructure.Modules.Customers;
using LendingSystem.Infrastructure.Modules.Loans;
using LendingSystem.Infrastructure.Modules.Payments;
using LendingSystem.Infrastructure.Modules.CollectorAppCredentials;
using LendingSystem.Infrastructure.Modules.Collectors;
using LendingSystem.Infrastructure.Modules.AppVersions;
using LendingSystem.Infrastructure.Modules.LauncherSecrets;
using LendingSystem.Infrastructure.Modules.ApkBuilds;
using LendingSystem.Infrastructure.Modules.Dashboard;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules
{
    public static class FeatureModulesDependencyInjection
    {
        public static IServiceCollection AddFeatureModules(this IServiceCollection services)
        {
            services.AddAuthModule();
            services.AddCustomersModule();
            services.AddLoansModule();
            services.AddPaymentsModule();
            services.AddCashMovementsModule();
            services.AddCollectorCredentialsModule();
            services.AddCollectorsModule();
            services.AddAppVersionsModule();
            services.AddLauncherSecretsModule();
            services.AddApkBuildsModule();
            services.AddDashboardModule();

            return services;
        }
    }
}
