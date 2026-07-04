using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Domain.Entities;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.Payments.Infrastructure
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            await _context.Payments.AddAsync(payment, cancellationToken);
        }
    }
}