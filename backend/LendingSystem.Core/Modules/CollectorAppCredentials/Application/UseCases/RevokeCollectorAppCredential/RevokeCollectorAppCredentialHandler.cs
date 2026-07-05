using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.RevokeCollectorAppCredential
{
    public sealed class RevokeCollectorAppCredentialHandler : IRequestHandler<RevokeCollectorAppCredentialCommand, Result<bool>>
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

        public async Task<Result<bool>> Handle(RevokeCollectorAppCredentialCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar existencia del cobrador
            var collector = await _repository.GetCollectorByIdAsync(request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<bool>.Failure(ResultErrorType.NotFound, "El cobrador especificado no existe.");
            }

            // 2. Validar que pertenezca al mismo Tenant
            if (collector.TenantId != request.TenantId)
            {
                return Result<bool>.Failure(ResultErrorType.Unauthorized, "No está autorizado para revocar credenciales de este cobrador.");
            }

            // 3. Cargar y revocar todas las credenciales de la APK de este cobrador
            var credentials = await _repository.GetByCollectorIdAsync(request.CollectorId, cancellationToken);
            string reason = request.RotationReason ?? "AdministrativeReset";

            foreach (var cred in credentials)
            {
                if (cred.Status == CollectorAppCredentialStatus.Active)
                {
                    cred.Revoke(revokedByUserId: null, rotationReason: reason);
                    _repository.Update(cred);
                }
            }

            // 4. Revocar todas las sesiones del cobrador en la tabla user_sessions
            // Esto desloguea la APK inmediatamente incluso si tienen un JWT guardado.
            await _sessionRepository.RevokeAllUserSessionsAsync(collector.UserId);

            // 5. Confirmar cambios en la base de datos
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
