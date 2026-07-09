using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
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

            // Activar el cobrador automáticamente ya que ahora tendrá credenciales
            if (!collector.IsActive)
            {
                collector.Activate();
            }


            // 3. Revocar credenciales activas previas e incrementar versión
            var existingCredentials = await _repository.GetByCollectorIdAsync(request.CollectorId, cancellationToken)
                ?? Enumerable.Empty<CollectorAppCredential>();
            int nextVersion = 1;
            
            // Determinar la razón por defecto basada en si ya tenía credenciales
            bool hasPreviousCredentials = existingCredentials.Any();
            string? reason = request.RotationReason;
            if (string.IsNullOrWhiteSpace(reason))
            {
                reason = hasPreviousCredentials 
                    ? "Rotación manual por administrador (regeneración de credenciales)" 
                    : "Configuración inicial del dispositivo";
            }

            foreach (var cred in existingCredentials)

            {
                if (cred.CredentialVersion >= nextVersion)
                {
                    nextVersion = cred.CredentialVersion + 1;
                }

                if (cred.Status == CollectorAppCredentialStatus.Active)
                {
                    cred.Revoke(revokedByUserId: request.CreatedByUserId, rotationReason: reason ?? "ManualRotation");
                    _repository.Update(cred);
                }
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

            // 5. Crear la entidad Credential con versión incrementada
            var credential = new CollectorAppCredential(
                id: Guid.NewGuid(),
                collectorId: request.CollectorId,
                userId: collector.UserId,
                tenantId: request.TenantId,
                credentialHash: hash,
                credentialPrefix: credentialPrefix,
                createdByUserId: request.CreatedByUserId,
                credentialVersion: nextVersion
            );

            // 6. Guardar en base de datos
            await _repository.AddAsync(credential, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new GenerateCollectorAppCredentialResult(
                CollectorId:          credential.CollectorId,
                UserId:               credential.UserId,
                CredentialPlainText:  credentialPlainText,
                CredentialPrefix:     credential.CredentialPrefix,
                CredentialVersion:    credential.CredentialVersion,
                Status:               credential.Status.ToString()
            );

            return Result<GenerateCollectorAppCredentialResult>.Success(resultPayload);
        }
    }
}
