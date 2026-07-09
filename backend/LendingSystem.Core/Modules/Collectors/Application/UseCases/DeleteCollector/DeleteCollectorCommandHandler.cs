using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.DeleteCollector
{
    public sealed class DeleteCollectorCommandHandler : IRequestHandler<DeleteCollectorCommand, Result<Unit>>
    {
        private readonly ICollectorRepository _collectorRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCollectorCommandHandler(
            ICollectorRepository collectorRepository, 
            IUnitOfWork unitOfWork)
        {
            _collectorRepository = collectorRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(DeleteCollectorCommand request, CancellationToken cancellationToken)
        {
            var collector = await _collectorRepository.GetByIdAndTenantIdAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<Unit>.Failure(ResultErrorType.NotFound, "El cobrador solicitado no existe.");
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                // Eliminación lógica del cobrador y su usuario de acceso
                collector.Delete();
                collector.User?.Delete();

                _collectorRepository.Update(collector);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return Result<Unit>.Success(Unit.Value);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result<Unit>.Failure(ResultErrorType.ValidationError, $"Error al eliminar el cobrador: {ex.Message}");
            }
        }
    }
}
