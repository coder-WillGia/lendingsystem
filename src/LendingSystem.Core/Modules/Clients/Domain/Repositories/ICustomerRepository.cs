using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Clients.Domain.Entities;

namespace LendingSystem.Core.Modules.Clients.Domain.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Customer?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Customer>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
        void Update(Customer customer);
    }
}