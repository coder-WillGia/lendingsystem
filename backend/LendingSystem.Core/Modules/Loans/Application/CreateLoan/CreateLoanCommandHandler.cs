using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Entities;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public class CreateLoanCommandHandler : IRequestHandler<CreateLoanCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly ILoanConfigurationRepository _loanConfigurationRepository;
        private readonly ICollectorRepository _collectorRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantProvider _tenantProvider;

        public CreateLoanCommandHandler(
            ICustomerRepository customerRepository,
            ILoanRepository loanRepository,
            ILoanConfigurationRepository loanConfigurationRepository,
            ICollectorRepository collectorRepository,
            IUnitOfWork unitOfWork,
            ITenantProvider tenantProvider)
        {
            _customerRepository = customerRepository;
            _loanRepository = loanRepository;
            _loanConfigurationRepository = loanConfigurationRepository;
            _collectorRepository = collectorRepository;
            _unitOfWork = unitOfWork;
            _tenantProvider = tenantProvider;
        }

        public async Task<Guid> Handle(CreateLoanCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantProvider.GetTenantId();
            if (tenantId == null || tenantId == Guid.Empty)
            {
                throw new InvalidOperationException("Se requiere un contexto de empresa (tenant) activo.");
            }

            // 1. Validar cliente y pertenencia al tenant
            var customer = await _customerRepository.GetByIdAsync(tenantId.Value, request.CustomerId, cancellationToken);
            if (customer == null)
            {
                throw new InvalidOperationException("El cliente especificado no existe.");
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

            // Validar límites de fecha retroactiva según rol
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (request.IsAdmin)
            {
                if (request.FirstPaymentDate < today.AddDays(-7))
                {
                    throw new InvalidOperationException("La fecha del primer pago no puede exceder los 7 días en el pasado.");
                }
            }
            else
            {
                if (request.FirstPaymentDate < today)
                {
                    throw new InvalidOperationException("La fecha del primer pago no puede ser en el pasado para cobradores.");
                }
            }

            // Calcular fecha de otorgamiento (fecha de inicio del préstamo)
            DateTime? startDate = null;
            if (request.FirstPaymentDate < today)
            {
                var localStart = request.FirstPaymentDate.ToDateTime(TimeOnly.MinValue).AddDays(-1);
                startDate = DateTime.SpecifyKind(localStart, DateTimeKind.Utc);
            }

            // 4. Validar préstamo activo/vencido único
            var activeLoan = await _loanRepository.GetActiveByCustomerIdAsync(request.CustomerId, cancellationToken);
            if (activeLoan != null)
            {
                throw new InvalidOperationException("El cliente ya posee un préstamo activo o vencido.");
            }

            // 5. Resolver cobrador creador/originador (si es Admin, es Oficina Central)
            Guid resolvedCollectorId;
            if (request.CreatedByCollectorId.HasValue && request.CreatedByCollectorId.Value != Guid.Empty)
            {
                resolvedCollectorId = request.CreatedByCollectorId.Value;
            }
            else
            {
                var officeCollector = await _collectorRepository.GetOfficeBoxByTenantIdAsync(tenantId.Value, cancellationToken);
                if (officeCollector == null)
                {
                    throw new InvalidOperationException("No se encontró la Caja Oficina Central (caja administrativa) para esta empresa.");
                }
                resolvedCollectorId = officeCollector.Id;
            }

            // 6. Crear la entidad Loan
            var loan = new Loan(
                tenantId.Value,
                request.CustomerId,
                resolvedCollectorId,
                request.CreatedByUserId,
                loanConfig.Id,
                request.Amount,
                loanConfig.InterestRate,
                loanConfig.TermInDays,
                request.FirstPaymentDate,
                request.LastPaymentDate,
                request.ExcludeSundays,
                startDate
            );

            // 7. Generar el cronograma
            loan.GenerateSchedule(request.FirstPaymentDate, request.LastPaymentDate, request.ExcludeSundays);

            await _loanRepository.AddAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return loan.Id;
        }
    }
}