using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.Loans.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.Loans
{
    public static class LoansModuleConfiguration
    {
        public static IServiceCollection AddLoansModule(this IServiceCollection services)
        {
            services.AddScoped<ILoanRepository, LoanRepository>();
            services.AddScoped<ILoanConfigurationRepository, LoanConfigurationRepository>();
            return services;
        }
    }
}
