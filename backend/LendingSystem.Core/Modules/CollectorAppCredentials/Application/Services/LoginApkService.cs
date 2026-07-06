using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.Services
{
    public sealed class LoginApkService : ILoginApkService
    {
        private readonly ICollectorAppCredentialRepository _repository;
        private readonly ICredentialHasher _hasher;
        private readonly IUserRepository _userRepository;
        private readonly IUserSessionRepository _sessionRepository;
        private readonly ITokenGenerator _tokenGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public LoginApkService(
            ICollectorAppCredentialRepository repository,
            ICredentialHasher hasher,
            IUserRepository userRepository,
            IUserSessionRepository sessionRepository,
            ITokenGenerator tokenGenerator,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _hasher = hasher;
            _userRepository = userRepository;
            _sessionRepository = sessionRepository;
            _tokenGenerator = tokenGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<LoginApkResult>> LoginApkAsync(LoginApkCommand command, CancellationToken ct)
        {
            // 1. Validar inputs
            if (string.IsNullOrWhiteSpace(command.Credential))
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.ValidationError, "La credencial de la APK es requerida.");
            }

            if (command.InstallationId == Guid.Empty)
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.ValidationError, "El identificador de instalación (InstallationId) es requerido.");
            }

            // Iniciar transacción atómica
            await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                // 2. Calcular el hash HMAC-SHA256 de la credencial enviada
                string hash = _hasher.HashCredential(command.Credential);

                // 3. Buscar credencial activa
                var credential = await _repository.GetActiveByCredentialHashAsync(hash, ct);
                if (credential == null)
                {
                    await _unitOfWork.RollbackTransactionAsync(ct);
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "La credencial proporcionada no es válida o ha sido revocada.");
                }

                // 4. Validar estado
                if (credential.Status != CollectorAppCredentialStatus.Active || credential.RevokedAt.HasValue)
                {
                    await _unitOfWork.RollbackTransactionAsync(ct);
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "La credencial del cobrador se encuentra inactiva o revocada.");
                }

                // 5. Validar expiración
                if (credential.ExpiresAt.HasValue && credential.ExpiresAt.Value <= DateTime.UtcNow)
                {
                    credential.Expire();
                    _repository.Update(credential);
                    await _unitOfWork.SaveChangesAsync(ct);
                    await _unitOfWork.CommitTransactionAsync(ct);
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "La credencial ha expirado.");
                }

                // 6. Device Binding
                if (credential.InstallationId.HasValue)
                {
                    if (credential.InstallationId.Value != command.InstallationId)
                    {
                        await _unitOfWork.RollbackTransactionAsync(ct);
                        return Result<LoginApkResult>.Failure(
                            ResultErrorType.Unauthorized, 
                            "Esta APK ya se encuentra vinculada a otro dispositivo.",
                            "DEVICE_ALREADY_BOUND"
                        );
                    }
                }

                // Actualizar o registrar metadatos de auditoría en la credencial
                credential.Use(
                    command.InstallationId, 
                    command.DeviceName, 
                    command.DeviceModel, 
                    command.Platform, 
                    command.AppVersion, 
                    command.AppBuildNumber
                );
                credential.UpdateLastVersionCheck();
                _repository.Update(credential);

                // 7. Cargar y validar usuario asociado
                var user = await _userRepository.FindByIdWithRolesAsync(credential.UserId);
                if (user == null || !user.IsActive || user.IsDeleted)
                {
                    await _unitOfWork.RollbackTransactionAsync(ct);
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "El usuario asociado a este cobrador está inactivo o no existe.");
                }

                // 8. Cargar y validar el perfil del cobrador
                var collector = await _repository.GetCollectorByIdAsync(credential.CollectorId, ct);
                if (collector == null)
                {
                    await _unitOfWork.RollbackTransactionAsync(ct);
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "El perfil del cobrador asociado no existe o está inactivo.");
                }

                // 9. Validar el rol de cobrador "Collector"
                var roles = user.UserRoles
                    .Select(ur => ur.Role.Name)
                    .Distinct()
                    .ToList();

                if (!roles.Contains("Collector"))
                {
                    await _unitOfWork.RollbackTransactionAsync(ct);
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "Acceso denegado: El usuario no posee el rol de cobrador (Collector).");
                }

                var permissions = user.UserRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.Code)
                    .Distinct()
                    .ToList();

                // 10. Sesión única (Revocar previas)
                await _sessionRepository.RevokeAllUserSessionsAsync(user.Id);

                var sessionId = Guid.NewGuid();
                var expiresAt = DateTime.UtcNow.AddHours(8); // Expiración estándar de sesión de 8 horas

                var newSession = new UserSession(
                    Guid.NewGuid(),
                    user.Id,
                    sessionId,
                    expiresAt,
                    deviceId: command.InstallationId.ToString(),
                    deviceName: command.DeviceName
                );
                await _sessionRepository.AddAsync(newSession);

                // Confirmar transacción SQL atómica
                await _unitOfWork.SaveChangesAsync(ct);
                await _unitOfWork.CommitTransactionAsync(ct);

                // 11. Generar token JWT firmado e inyectar el collectorId
                var (accessToken, tokenExpiresAt) = _tokenGenerator.Generate(user, roles, permissions, sessionId, credential.CollectorId);

                // Preparación para futuras actualizaciones de la APK
                var appInfo = new AppVersionDto(
                    UpdateRequired: false,
                    LatestVersion: command.AppVersion ?? "1.0.0",
                    DownloadUrl: null
                );

                var resultPayload = new LoginApkResult(
                    AccessToken: accessToken,
                    RefreshToken: sessionId.ToString(),
                    ExpiresAt: tokenExpiresAt,
                    Collector: new CollectorLoginDto(
                        Id: collector.Id,
                        FullName: user.FullName,
                        Email: user.Email,
                        TenantId: collector.TenantId,
                        Role: "Collector"
                    ),
                    Permissions: permissions,
                    App: appInfo
                );

                return Result<LoginApkResult>.Success(resultPayload);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }
    }
}
