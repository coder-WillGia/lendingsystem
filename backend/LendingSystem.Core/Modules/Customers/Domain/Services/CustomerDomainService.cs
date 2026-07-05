using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Domain.Services
{
    public class CustomerDomainService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerDomainService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        /// <summary>
        /// Valida la regla de negocio que prohíbe duplicar documentos de identidad
        /// dentro de la misma empresa (tenant), incluyendo cuentas inactivas o borradas lógicamente.
        /// </summary>
        public async Task<bool> IsNationalIdUniqueAsync(Guid tenantId, string nationalId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                return false;

            var exists = await _customerRepository.ExistsByNationalIdIncludingDeletedAsync(tenantId, nationalId, ct);
            return !exists;
        }

        /// <summary>
        /// Valida la regla de negocio que prohíbe duplicar números de teléfono celulares
        /// dentro de la misma empresa (tenant), incluyendo cuentas inactivas o borradas lógicamente.
        /// </summary>
        public async Task<bool> IsPhoneNumberUniqueAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var exists = await _customerRepository.ExistsByPhoneNumberIncludingDeletedAsync(tenantId, phoneNumber, ct);
            return !exists;
        }
    }
}
