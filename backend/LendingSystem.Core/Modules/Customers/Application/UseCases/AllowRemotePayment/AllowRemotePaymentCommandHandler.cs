using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.AllowRemotePayment
{
    /// <summary>
    /// Manejador para conceder el permiso especial de cobro remoto y extensión de tiempo
    /// sobre la reserva de ruta de un cliente.
    /// </summary>
    public sealed class AllowRemotePaymentCommandHandler : IRequestHandler<AllowRemotePaymentCommand, Result<bool>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AllowRemotePaymentCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(AllowRemotePaymentCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar parámetros de entrada
            if (request.TenantId == Guid.Empty || request.CustomerId == Guid.Empty || request.CollectorId == Guid.Empty)
            {
                return Result<bool>.Failure(ResultErrorType.ValidationError, "Los identificadores obligatorios no pueden estar vacíos.");
            }

            // 2. Buscar la reserva de ruta activa asociada al cliente
            var reservation = await _customerRepository.GetActiveReservationAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (reservation == null)
            {
                return Result<bool>.Failure(ResultErrorType.NotFound, "No se encontró una ruta de cobro activa registrada para este cliente.");
            }

            // 3. Validar propiedad de la reserva
            if (reservation.CollectorId != request.CollectorId)
            {
                return Result<bool>.Failure(ResultErrorType.Conflict, "Esta ruta de cobro se encuentra reservada por otro cobrador.");
            }

            // 4. Conceder el permiso especial y renovar 15 minutos más de bloqueo
            reservation.EnableRemotePayment();

            // 5. Confirmar cambios en Neon PostgreSQL
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
