using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.GenerateCollectorAppCredential
{
    public sealed class GenerateCollectorAppCredentialHandler : IRequestHandler<GenerateCollectorAppCredentialCommand, Result<GenerateCollectorAppCredentialResult>>
    {
        private readonly ICollectorAppCredentialRepository _repository;
        private readonly ICredentialHasher _hasher;
        private readonly IUnitOfWork _unitOfWork;

        public GenerateCollectorAppCredentialHandler(
            ICollectorAppCredentialRepository repository,
            ICredentialHasher hasher,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _hasher = hasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<GenerateCollectorAppCredentialResult>> Handle(GenerateCollectorAppCredentialCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener cobrador y validar existencia
            var collector = await _repository.GetCollectorByIdAsync(request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<GenerateCollectorAppCredentialResult>.Failure(ResultErrorType.NotFound, "El cobrador especificado no existe.");
            }

            // 2. Validar pertenencia al mismo Tenant
            if (collector.TenantId != request.TenantId)
            {
                return Result<GenerateCollectorAppCredentialResult>.Failure(ResultErrorType.Unauthorized, "No está autorizado para administrar este cobrador.");
            }

            // 3. Revocar credenciales activas previas (sólo se permite una sesión de APK activa a la vez)
            var existingCredentials = await _repository.GetByCollectorIdAsync(request.CollectorId, cancellationToken);
            foreach (var cred in existingCredentials)
            {
                cred.Revoke();
                _repository.Update(cred);
            }

            // 4. Generar 32 bytes de seguridad
            byte[] randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            // Convertir a Base64Url
            string secureRandom = Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            string credentialPlainText = $"LSC_live_{secureRandom}";
            string credentialPrefix = credentialPlainText.Substring(0, 16);

            // Calcular HMAC-SHA256
            string hash = _hasher.HashCredential(credentialPlainText);

            // 5. Crear la entidad Credential
            var credential = new CollectorAppCredential(
                id: Guid.NewGuid(),
                collectorId: request.CollectorId,
                userId: collector.UserId,
                tenantId: request.TenantId,
                credentialHash: hash,
                credentialPrefix: credentialPrefix,
                createdByUserId: request.CreatedByUserId
            );

            // 6. Guardar en base de datos
            await _repository.AddAsync(credential, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new GenerateCollectorAppCredentialResult(
                CollectorId:          credential.CollectorId,
                UserId:               credential.UserId,
                CredentialPlainText:  credentialPlainText,
                CredentialPrefix:     credential.CredentialPrefix
            );

            return Result<GenerateCollectorAppCredentialResult>.Success(resultPayload);
        }
    }
}
