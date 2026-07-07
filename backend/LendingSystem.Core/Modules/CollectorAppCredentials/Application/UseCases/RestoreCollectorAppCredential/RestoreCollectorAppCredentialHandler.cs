using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RestoreCollectorAppCredential
{
    public sealed class RestoreCollectorAppCredentialHandler : IRequestHandler<RestoreCollectorAppCredentialCommand, Result<RestoreCollectorAppCredentialResult>>
    {
        private readonly ICollectorAppCredentialRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public RestoreCollectorAppCredentialHandler(
            ICollectorAppCredentialRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<RestoreCollectorAppCredentialResult>> Handle(RestoreCollectorAppCredentialCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar existencia del cobrador
            var collector = await _repository.GetCollectorByIdAsync(request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<RestoreCollectorAppCredentialResult>.Failure(ResultErrorType.NotFound, "El cobrador especificado no existe.");
            }

            // 2. Validar que pertenezca al mismo Tenant
            if (collector.TenantId != request.TenantId)
            {
                return Result<RestoreCollectorAppCredentialResult>.Failure(ResultErrorType.Unauthorized, "No está autorizado para gestionar credenciales de este cobrador.");
            }

            // 3. Cargar todas las credenciales de la APK de este cobrador
            var credentials = await _repository.GetByCollectorIdAsync(request.CollectorId, cancellationToken);

            // Regla de Seguridad: Si ya posee una credencial móvil activa, NO se puede restaurar ninguna credencial
            var activeCredential = credentials.FirstOrDefault(c => c.Status == CollectorAppCredentialStatus.Active);
            if (activeCredential != null)
            {
                return Result<RestoreCollectorAppCredentialResult>.Failure(ResultErrorType.ValidationError, "El cobrador ya posee una credencial móvil activa. No es necesario realizar la restauración.");
            }

            // 4. Buscar la última credencial revocada (historial) ordenada por fecha de creación desc
            var lastRevokedCredential = credentials
                .Where(c => c.Status == CollectorAppCredentialStatus.Revoked)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefault();

            if (lastRevokedCredential == null)
            {
                return Result<RestoreCollectorAppCredentialResult>.Failure(ResultErrorType.ValidationError, "El cobrador no tiene ninguna credencial móvil previamente revocada que pueda ser restaurada.");
            }

            // 5. Restaurar la credencial inactiva de forma segura en el modelo de dominio
            lastRevokedCredential.Restore();
            _repository.Update(lastRevokedCredential);

            // 6. Guardar cambios en base de datos
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new RestoreCollectorAppCredentialResult(
                Message: "La credencial de la APK para el cobrador ha sido restaurada exitosamente. El acceso al sistema ha sido restablecido.",
                CollectorId: collector.Id,
                UserId: collector.UserId,
                Status: lastRevokedCredential.Status.ToString(),
                RestoredAt: DateTime.UtcNow
            );

            return Result<RestoreCollectorAppCredentialResult>.Success(resultPayload);
        }
    }
}
