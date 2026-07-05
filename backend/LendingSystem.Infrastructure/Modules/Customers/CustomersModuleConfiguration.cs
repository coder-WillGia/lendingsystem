using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Customers.Domain.Services;
using LendingSystem.Infrastructure.Modules.Customers.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LendingSystem.Infrastructure.Modules.Customers
{
    public static class CustomersModuleConfiguration
    {
        public static IServiceCollection AddCustomersModule(this IServiceCollection services)
        {
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<CustomerDomainService>();
            return services;
        }
    }
}
