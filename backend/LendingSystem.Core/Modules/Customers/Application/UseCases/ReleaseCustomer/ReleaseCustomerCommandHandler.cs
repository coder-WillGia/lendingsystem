using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.ReleaseCustomer
{
    /// <summary>
    /// Manejador para procesar la liberación (cancelación) manual de la reserva de ruta de un cliente.
    /// Valida que la solicitud pertenezca al cobrador correcto.
    /// </summary>
    public sealed class ReleaseCustomerCommandHandler : IRequestHandler<ReleaseCustomerCommand, Result<bool>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReleaseCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(ReleaseCustomerCommand request, CancellationToken cancellationToken)
        {
            // --- VALIDACIONES DE ENTRADA ---
            if (request.TenantId == Guid.Empty)
            {
                return Result<bool>.Failure(ResultErrorType.ValidationError, "El ID de la empresa (Tenant) no puede estar vacío.");
            }
            if (request.CustomerId == Guid.Empty)
            {
                return Result<bool>.Failure(ResultErrorType.ValidationError, "El ID del cliente no puede estar vacío.");
            }
            if (request.CollectorId == Guid.Empty)
            {
                return Result<bool>.Failure(ResultErrorType.ValidationError, "El ID del cobrador no puede estar vacío.");
            }

            // 1. Obtener la reserva activa de este cliente
            var activeReservation = await _customerRepository.GetActiveReservationAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (activeReservation != null)
            {
                // 2. Regla de seguridad: Solo el cobrador que reservó la ruta originalmente puede cancelarla.
                if (activeReservation.CollectorId != request.CollectorId)
                {
                    return Result<bool>.Failure(
                        ResultErrorType.Unauthorized,
                        "No tienes permisos para liberar esta ruta reservada por otro cobrador."
                    );
                }

                // 3. Eliminar la reserva físicamente de la base de datos
                _customerRepository.DeleteReservation(activeReservation);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            // Devolvemos éxito incluso si la reserva ya no existía (idempotencia)
            return Result<bool>.Success(true);
        }
    }
}
