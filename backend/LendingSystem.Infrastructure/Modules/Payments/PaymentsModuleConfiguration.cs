using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.Payments.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.Payments
{
    public static class PaymentsModuleConfiguration
    {
        public static IServiceCollection AddPaymentsModule(this IServiceCollection services)
        {
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            return services;
        }
    }
}
