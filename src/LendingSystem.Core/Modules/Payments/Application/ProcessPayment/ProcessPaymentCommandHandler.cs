using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Domain.Entities;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;
using MediatR;

namespace LendingSystem.Core.Modules.Payments.Application.ProcessPayment
{
    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICashMovementRepository _cashMovementRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantProvider _tenantProvider;

        public ProcessPaymentCommandHandler(
            ILoanRepository loanRepository,
            IPaymentRepository paymentRepository,
            ICashMovementRepository cashMovementRepository,
            IUnitOfWork unitOfWork,
            ITenantProvider tenantProvider)
        {
            _loanRepository = loanRepository;
            _paymentRepository = paymentRepository;
            _cashMovementRepository = cashMovementRepository;
            _unitOfWork = unitOfWork;
            _tenantProvider = tenantProvider;
        }

        public async Task Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantProvider.GetTenantId();
            if (tenantId == null || tenantId == Guid.Empty)
            {
                throw new InvalidOperationException("Active tenant context is required.");
            }

            var loan = await _loanRepository.GetByIdAsync(request.LoanId, cancellationToken);
            if (loan == null)
            {
                throw new InvalidOperationException("The specified loan does not exist.");
            }

            if (loan.OutstandingBalance.Amount <= 0)
            {
                throw new InvalidOperationException("The loan is already fully paid.");
            }

            loan.RegisterPayment(request.Amount, DateTime.UtcNow);

            var location = new Location(request.Latitude, request.Longitude);
            var payment = new Payment(
                tenantId.Value,
                request.LoanId,
                request.CollectorId,
                request.Amount,
                location,
                request.CollectionAddress,
                request.Notes
            );

            var cashMovement = new CashMovement(
                tenantId.Value,
                request.CollectorId,
                CashMovementType.Inflow,
                request.Amount,
                $"Collection of installment - Loan ID: {loan.Id}",
                authorizedById: request.CollectorId
            );

            await _paymentRepository.AddAsync(payment, cancellationToken);
            await _cashMovementRepository.AddAsync(cashMovement, cancellationToken);

            _loanRepository.Update(loan);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}