using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.ReleaseCustomer
{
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
            var activeReservation = await _customerRepository.GetActiveReservationAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (activeReservation != null)
            {
                // Solo el cobrador que lo reservó (o un administrador) puede liberarlo
                if (activeReservation.CollectorId != request.CollectorId)
                {
                    return Result<bool>.Failure(
                        ResultErrorType.Unauthorized,
                        "No tienes permisos para liberar esta ruta reservada por otro cobrador."
                    );
                }

                _customerRepository.DeleteReservation(activeReservation);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return Result<bool>.Success(true);
        }
    }
}
