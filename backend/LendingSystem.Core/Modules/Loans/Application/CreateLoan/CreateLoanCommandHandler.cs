using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Entities;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public class CreateLoanCommandHandler : IRequestHandler<CreateLoanCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantProvider _tenantProvider;

        public CreateLoanCommandHandler(
            ICustomerRepository customerRepository,
            ILoanRepository loanRepository,
            IUnitOfWork unitOfWork,
            ITenantProvider tenantProvider)
        {
            _customerRepository = customerRepository;
            _loanRepository = loanRepository;
            _unitOfWork = unitOfWork;
            _tenantProvider = tenantProvider;
        }

        public async Task<Guid> Handle(CreateLoanCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantProvider.GetTenantId();
            if (tenantId == null || tenantId == Guid.Empty)
            {
                throw new InvalidOperationException("Active tenant context is required.");
            }

            var customer = await _customerRepository.GetByIdAsync(tenantId.Value, request.CustomerId, cancellationToken);
            if (customer == null)
            {
                throw new InvalidOperationException("The specified customer does not exist.");
            }

            var activeLoan = await _loanRepository.GetActiveByCustomerIdAsync(request.CustomerId, cancellationToken);
            if (activeLoan != null)
            {
                throw new InvalidOperationException("The customer already has an active or overdue loan.");
            }

            var loan = new Loan(
                tenantId.Value,
                request.CustomerId,
                request.CreatedByCollectorId,
                request.Amount,
                request.InterestRate,
                request.TermInDays,
                DateTime.UtcNow
            );

            loan.GenerateSchedule(request.FirstPaymentDate, skipSundays: true);

            await _loanRepository.AddAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return loan.Id;
        }
    }
}