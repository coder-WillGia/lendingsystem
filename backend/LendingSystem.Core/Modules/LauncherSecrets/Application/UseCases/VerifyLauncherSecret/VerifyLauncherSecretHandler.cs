using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.LauncherSecrets.Application.Ports;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using MediatR;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.VerifyLauncherSecret
{
    public sealed class VerifyLauncherSecretHandler : IRequestHandler<VerifyLauncherSecretCommand, Result<VerifyLauncherSecretResult>>
    {
        private readonly ICollectorAppCredentialRepository _credentialRepository;
        private readonly ICredentialHasher _hasher;
        private readonly ISecretLauncherCodeRepository _launcherCodeRepository;

        public VerifyLauncherSecretHandler(
            ICollectorAppCredentialRepository credentialRepository,
            ICredentialHasher hasher,
            ISecretLauncherCodeRepository launcherCodeRepository)
        {
            _credentialRepository = credentialRepository;
            _hasher = hasher;
            _launcherCodeRepository = launcherCodeRepository;
        }

        public async Task<Result<VerifyLauncherSecretResult>> Handle(VerifyLauncherSecretCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Credential))
            {
                return Result<VerifyLauncherSecretResult>.Failure(ResultErrorType.ValidationError, "La credencial de la APK es requerida.");
            }

            if (string.IsNullOrWhiteSpace(request.LauncherCode))
            {
                return Result<VerifyLauncherSecretResult>.Failure(ResultErrorType.ValidationError, "El código secreto es requerido.");
            }

            // 1. Validar la credencial de la APK
            string hash = _hasher.HashCredential(request.Credential);
            var credential = await _credentialRepository.GetActiveByCredentialHashAsync(hash, cancellationToken);
            
            if (credential == null || 
                credential.Status != CollectorAppCredentialStatus.Active || 
                credential.RevokedAt.HasValue || 
                (credential.ExpiresAt.HasValue && credential.ExpiresAt.Value <= DateTime.UtcNow))
            {
                return Result<VerifyLauncherSecretResult>.Failure(ResultErrorType.Unauthorized, "La credencial proporcionada no es válida o ha sido revocada.");
            }

            // 2. Buscar el código secreto del launcher para el Tenant de la credencial
            var secretCode = await _launcherCodeRepository.GetByTenantIdAsync(credential.TenantId, cancellationToken);

            string expectedCode = "134#"; // Código señuelo por defecto
            if (secretCode != null && secretCode.IsActive)
            {
                expectedCode = secretCode.LauncherCode;
            }

            // 3. Comparar
            bool isValid = request.LauncherCode == expectedCode;
            if (isValid)
            {
                return Result<VerifyLauncherSecretResult>.Success(new VerifyLauncherSecretResult(true, "Código secreto validado exitosamente."));
            }
            else
            {
                return Result<VerifyLauncherSecretResult>.Failure(ResultErrorType.ValidationError, "El código secreto ingresado no es válido para esta aplicación.");
            }
        }
    }
}
