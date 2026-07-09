using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.UpdateCollector
{
    public sealed class UpdateCollectorHandler : IRequestHandler<UpdateCollectorCommand, Result<UpdateCollectorResult>>
    {
        private readonly ICollectorRepository _collectorRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCollectorHandler(
            ICollectorRepository collectorRepository, 
            IUserRepository userRepository, 
            IUnitOfWork unitOfWork)
        {
            _collectorRepository = collectorRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<UpdateCollectorResult>> Handle(UpdateCollectorCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener cobrador
            var collector = await _collectorRepository.GetByIdAndTenantIdAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<UpdateCollectorResult>.Failure(ResultErrorType.NotFound, "El cobrador solicitado no existe.");
            }

            // 2. Validar que no se envíen datos vacíos
            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return Result<UpdateCollectorResult>.Failure(ResultErrorType.ValidationError, "El nombre del cobrador es obligatorio y no puede enviarse vacío.");
            }
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<UpdateCollectorResult>.Failure(ResultErrorType.ValidationError, "El correo electrónico es obligatorio y no puede enviarse vacío.");
            }
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return Result<UpdateCollectorResult>.Failure(ResultErrorType.ValidationError, "El número de teléfono es obligatorio y no puede enviarse vacío.");
            }

            // 3. Validar correo único si cambió
            if (collector.User != null && !string.Equals(collector.User.Email, request.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (await _userRepository.ExistsByEmailAsync(request.Email))
                {
                    return Result<UpdateCollectorResult>.Failure(ResultErrorType.Conflict, $"El correo electrónico '{request.Email}' ya se encuentra registrado por otro usuario.");
                }
            }

            // 4. Validar teléfono único si cambió
            if (!string.Equals(collector.PhoneNumber, request.PhoneNumber, StringComparison.OrdinalIgnoreCase))
            {
                if (await _collectorRepository.ExistsByPhoneNumberAsync(request.TenantId, request.PhoneNumber, cancellationToken))
                {
                    return Result<UpdateCollectorResult>.Failure(ResultErrorType.Conflict, $"El número de teléfono '{request.PhoneNumber}' ya está registrado para otro cobrador de esta empresa.");
                }
            }

            // 5. Actualizar en transacción
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                // Actualizar datos del cobrador
                collector.User?.UpdateProfile(request.FullName, request.Email);
                
                // Actualizar teléfono
                var setVal = typeof(Collector).GetProperty(nameof(Collector.PhoneNumber));
                setVal?.SetValue(collector, request.PhoneNumber);

                // Activar o desactivar tanto al cobrador como a su usuario asociado
                if (request.IsActive)
                {
                    collector.Activate();
                    collector.User?.Activate();
                }
                else
                {
                    collector.Deactivate();
                    collector.User?.Deactivate();
                }

                _collectorRepository.Update(collector);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var resultPayload = new UpdateCollectorResult(
                    Id: collector.Id,
                    FullName: collector.User?.FullName ?? "Sin nombre",
                    Email: collector.User?.Email ?? "",
                    PhoneNumber: collector.PhoneNumber,
                    IsActive: collector.IsActive
                );

                return Result<UpdateCollectorResult>.Success(resultPayload);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result<UpdateCollectorResult>.Failure(ResultErrorType.ValidationError, $"Error al actualizar el cobrador: {ex.Message}");
            }
        }
    }
}
