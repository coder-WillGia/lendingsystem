using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Clients.Domain.Entities;
using LendingSystem.Core.Modules.Clients.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.Clients.Infrastructure
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Customers.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<Customer?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.NationalId == nationalId, cancellationToken);
        }

        public async Task<IEnumerable<Customer>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Customers.Where(c => c.IsActive).ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            await _context.Customers.AddAsync(customer, cancellationToken);
        }

        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
        }
    }
}