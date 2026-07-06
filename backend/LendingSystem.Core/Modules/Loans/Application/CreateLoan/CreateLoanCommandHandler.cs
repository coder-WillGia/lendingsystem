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
        private readonly ILoanConfigurationRepository _loanConfigurationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantProvider _tenantProvider;

        public CreateLoanCommandHandler(
            ICustomerRepository customerRepository,
            ILoanRepository loanRepository,
            ILoanConfigurationRepository loanConfigurationRepository,
            IUnitOfWork unitOfWork,
            ITenantProvider tenantProvider)
        {
            _customerRepository = customerRepository;
            _loanRepository = loanRepository;
            _loanConfigurationRepository = loanConfigurationRepository;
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

            // 1. Validar cliente y pertenencia al tenant
            var customer = await _customerRepository.GetByIdAsync(tenantId.Value, request.CustomerId, cancellationToken);
            if (customer == null)
            {
                throw new InvalidOperationException("The specified customer does not exist.");
            }

            // 2. Obtener y validar la configuración de préstamos
            var loanConfig = await _loanConfigurationRepository.GetByIdAsync(request.LoanConfigId, cancellationToken);
            if (loanConfig == null || !loanConfig.IsActive)
            {
                throw new InvalidOperationException("La configuración de préstamo seleccionada no existe o está inactiva.");
            }

            // 3. Validar rango de fechas coherente con el plazo
            int calendarDays = (request.LastPaymentDate.DayNumber - request.FirstPaymentDate.DayNumber) + 1;
            if (calendarDays != loanConfig.TermInDays)
            {
                throw new InvalidOperationException($"La diferencia entre la fecha de inicio y fin debe ser exactamente de {loanConfig.TermInDays} días calendario (recibido: {calendarDays} días).");
            }

            // 4. Validar préstamo activo/vencido único
            var activeLoan = await _loanRepository.GetActiveByCustomerIdAsync(request.CustomerId, cancellationToken);
            if (activeLoan != null)
            {
                throw new InvalidOperationException("The customer already has an active or overdue loan.");
            }

            // 5. Crear la entidad Loan
            var loan = new Loan(
                tenantId.Value,
                request.CustomerId,
                request.CreatedByCollectorId,
                loanConfig.Id,
                request.Amount,
                loanConfig.InterestRate,
                loanConfig.TermInDays,
                request.FirstPaymentDate,
                request.LastPaymentDate,
                request.ExcludeSundays
            );

            // 6. Generar el cronograma
            loan.GenerateSchedule(request.FirstPaymentDate, request.LastPaymentDate, request.ExcludeSundays);

            await _loanRepository.AddAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return loan.Id;
        }
    }
}