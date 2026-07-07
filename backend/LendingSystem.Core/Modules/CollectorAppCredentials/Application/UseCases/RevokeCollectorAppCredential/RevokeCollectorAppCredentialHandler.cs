using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RevokeCollectorAppCredential
{
    public sealed class RevokeCollectorAppCredentialHandler : IRequestHandler<RevokeCollectorAppCredentialCommand, Result<RevokeCollectorAppCredentialResult>>
    {
        private readonly ICollectorAppCredentialRepository _repository;
        private readonly IUserSessionRepository _sessionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RevokeCollectorAppCredentialHandler(
            ICollectorAppCredentialRepository repository,
            IUserSessionRepository sessionRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _sessionRepository = sessionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<RevokeCollectorAppCredentialResult>> Handle(RevokeCollectorAppCredentialCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar existencia del cobrador
            var collector = await _repository.GetCollectorByIdAsync(request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<RevokeCollectorAppCredentialResult>.Failure(ResultErrorType.NotFound, "El cobrador especificado no existe.");
            }

            // 2. Validar que pertenezca al mismo Tenant
            if (collector.TenantId != request.TenantId)
            {
                return Result<RevokeCollectorAppCredentialResult>.Failure(ResultErrorType.Unauthorized, "No está autorizado para revocar credenciales de este cobrador.");
            }

            // 3. Cargar las credenciales de la APK de este cobrador
            var credentials = await _repository.GetByCollectorIdAsync(request.CollectorId, cancellationToken);
            var activeCredential = credentials.FirstOrDefault(c => c.Status == CollectorAppCredentialStatus.Active);

            // Validar que exista al menos una credencial activa para revocar (Regla de Seguridad)
            if (activeCredential == null)
            {
                return Result<RevokeCollectorAppCredentialResult>.Failure(ResultErrorType.ValidationError, "El cobrador no posee ninguna credencial móvil activa o esta ya ha sido revocada.");
            }

            string reason = request.RotationReason ?? "AdministrativeReset";
            activeCredential.Revoke(revokedByUserId: request.CreatedByUserId, rotationReason: reason);
            _repository.Update(activeCredential);

            // 4. Revocar todas las sesiones del cobrador en la tabla user_sessions
            // Esto desloguea la APK inmediatamente incluso si tienen un JWT guardado.
            await _sessionRepository.RevokeAllUserSessionsAsync(collector.UserId);

            // 5. Confirmar cambios en la base de datos
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new RevokeCollectorAppCredentialResult(
                Message: "La credencial de la APK para el cobrador ha sido revocada exitosamente. El acceso al sistema ha sido bloqueado de inmediato.",
                CollectorId: collector.Id,
                UserId: collector.UserId,
                Status: activeCredential.Status.ToString(),
                RevokedAt: activeCredential.RevokedAt ?? DateTime.UtcNow
            );

            return Result<RevokeCollectorAppCredentialResult>.Success(resultPayload);
        }
    }
}
