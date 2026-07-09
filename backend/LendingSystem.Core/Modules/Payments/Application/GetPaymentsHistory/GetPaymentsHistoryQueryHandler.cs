using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Payments.Application.GetPaymentsHistory
{
    public sealed class GetPaymentsHistoryQueryHandler : IRequestHandler<GetPaymentsHistoryQuery, PagedResult<PaymentDetailDto>>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILoanRepository _loanRepository;

        public GetPaymentsHistoryQueryHandler(IPaymentRepository paymentRepository, ILoanRepository loanRepository)
        {
            _paymentRepository = paymentRepository;
            _loanRepository = loanRepository;
        }

        public async Task<PagedResult<PaymentDetailDto>> Handle(GetPaymentsHistoryQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (payments, totalCount) = await _paymentRepository.SearchDetailedPaymentsAsync(
                request.TenantId,
                request.LoanId,
                request.CustomerId,
                page,
                pageSize,
                cancellationToken
            );

            // Obtener cuotas pagadas para poder deducir el InstallmentNumber de forma robusta
            List<Guid> loanIds = payments.Select(p => p.LoanId).Distinct().ToList();
            var installments = loanIds.Any()
                ? await _loanRepository.GetPaidInstallmentsByLoanIdsAsync(loanIds, cancellationToken)
                : new List<LendingSystem.Core.Modules.Loans.Domain.Entities.Installment>();

            var dtos = payments.Select(p =>
            {
                // Deducir el número de cuota buscando la cuota de ese préstamo que coincida en monto y fecha aproximada de pago
                var matchingInstallment = installments
                    .Where(i => i.LoanId == p.LoanId && i.Amount.Amount == p.AmountPaid)
                    .FirstOrDefault(i => Math.Abs((i.PaidAt ?? DateTime.MinValue).Subtract(p.PaidAt).TotalSeconds) < 30);

                return new PaymentDetailDto(
                    PaymentId: p.PaymentId,
                    LoanId: p.LoanId,
                    CustomerId: p.CustomerId,
                    CustomerName: p.CustomerName,
                    CollectorId: p.CollectorId,
                    CollectorName: p.CollectorName,
                    InstallmentNumber: matchingInstallment?.InstallmentNumber,
                    AmountPaid: p.AmountPaid,
                    PaidAt: p.PaidAt,
                    Latitude: p.Latitude,
                    Longitude: p.Longitude,
                    CollectionAddress: p.CollectionAddress,
                    Notes: p.Notes
                );
            }).ToList();

            return PagedResult<PaymentDetailDto>.Create(dtos, totalCount, page, pageSize);
        }
    }
}
