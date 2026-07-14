using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.SimulateLoan
{
    public sealed class SimulateLoanQueryHandler : IRequestHandler<SimulateLoanQuery, SimulateLoanResult>
    {
        private readonly ILoanConfigurationRepository _loanConfigurationRepository;

        public SimulateLoanQueryHandler(ILoanConfigurationRepository loanConfigurationRepository)
        {
            _loanConfigurationRepository = loanConfigurationRepository;
        }

        public async Task<SimulateLoanResult> Handle(SimulateLoanQuery request, CancellationToken cancellationToken)
        {
            if (request.Amount <= 0)
            {
                throw new InvalidOperationException("El monto del préstamo debe ser mayor a cero.");
            }

            var loanConfig = await _loanConfigurationRepository.GetByIdAsync(request.LoanConfigId, cancellationToken);
            if (loanConfig == null || !loanConfig.IsActive)
            {
                throw new InvalidOperationException("La configuración de préstamo seleccionada no existe o está inactiva.");
            }

            // Calcular fecha de vencimiento final automáticamente en base al plazo de la plantilla
            DateOnly lastPaymentDate = request.FirstPaymentDate.AddDays(loanConfig.TermInDays - 1);

            // Calcular montos en base al interés
            decimal interestRateFraction = loanConfig.InterestRate / 100;
            decimal interestAmount = request.Amount * interestRateFraction;
            decimal totalDue = request.Amount + interestAmount;

            // Generar el cronograma en memoria replicando la lógica exacta de la entidad Loan
            var simulatedInstallments = new List<SimulatedInstallmentDto>();
            int totalInstallments = 0;
            DateOnly currentDate = request.FirstPaymentDate;

            while (currentDate <= lastPaymentDate)
            {
                if (currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    totalInstallments++;
                }
                currentDate = currentDate.AddDays(1);
            }

            if (totalInstallments == 0)
            {
                throw new InvalidOperationException("Debe existir al menos un día cobrable en el rango especificado.");
            }

            decimal installmentBaseAmount = Math.Floor(totalDue / totalInstallments);
            decimal remainder = totalDue - (installmentBaseAmount * totalInstallments);
            bool adjustFirst = string.Equals(request.AdjustmentPosition, "first", StringComparison.OrdinalIgnoreCase);

            currentDate = request.FirstPaymentDate;
            int installmentNumber = 1;
            while (currentDate <= lastPaymentDate)
            {
                if (currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    decimal amount;
                    if (adjustFirst)
                        amount = (installmentNumber == 1) ? (installmentBaseAmount + remainder) : installmentBaseAmount;
                    else
                        amount = (installmentNumber == totalInstallments) ? (installmentBaseAmount + remainder) : installmentBaseAmount;

                    simulatedInstallments.Add(new SimulatedInstallmentDto(installmentNumber, currentDate, amount));
                    installmentNumber++;
                }
                currentDate = currentDate.AddDays(1);
            }

            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
            var pagedInstallments = simulatedInstallments
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedResult = PagedResult<SimulatedInstallmentDto>.Create(pagedInstallments, simulatedInstallments.Count, page, pageSize);

            bool hasAdjustment = remainder > 0;
            int adjustedInstallmentNumber = hasAdjustment ? (adjustFirst ? 1 : totalInstallments) : 0;
            decimal adjustedInstallmentAmount = hasAdjustment ? (installmentBaseAmount + remainder) : 0.00m;

            return new SimulateLoanResult(
                PrincipalAmount: request.Amount,
                InterestRate: loanConfig.InterestRate,
                TermInDays: loanConfig.TermInDays,
                InterestAmount: interestAmount,
                TotalDue: totalDue,
                InstallmentBaseAmount: installmentBaseAmount,
                TotalInstallments: totalInstallments,
                FirstPaymentDate: request.FirstPaymentDate,
                LastPaymentDate: lastPaymentDate,
                ExcludeSundays: true,
                HasAdjustment: hasAdjustment,
                AdjustedInstallmentNumber: adjustedInstallmentNumber,
                AdjustedInstallmentAmount: adjustedInstallmentAmount,
                Installments: pagedResult
            );
        }
    }
}
