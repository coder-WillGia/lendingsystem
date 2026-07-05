using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed class LoginApkHandler : IRequestHandler<LoginApkCommand, Result<LoginApkResult>>
    {
        private readonly ICollectorAppCredentialRepository _repository;
        private readonly ICredentialHasher _hasher;
        private readonly IUserRepository _userRepository;
        private readonly IUserSessionRepository _sessionRepository;
        private readonly ITokenGenerator _tokenGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public LoginApkHandler(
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

        public async Task<Result<LoginApkResult>> Handle(LoginApkCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar formato de la credencial
            if (string.IsNullOrWhiteSpace(request.Credential))
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.ValidationError, "La credencial de la APK es requerida.");
            }

            if (request.InstallationId == Guid.Empty)
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.ValidationError, "El identificador de instalación (InstallationId) es requerido.");
            }

            // 2. Calcular el hash HMAC-SHA256 de la credencial enviada
            string hash = _hasher.HashCredential(request.Credential);

            // 3. Buscar credencial activa en base de datos
            var credential = await _repository.GetActiveByCredentialHashAsync(hash, cancellationToken);
            if (credential == null)
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "La credencial proporcionada no es válida o ha sido revocada.");
            }

            // 4. Validar estado de la credencial
            if (credential.Status != CollectorAppCredentialStatus.Active || credential.RevokedAt.HasValue)
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "La credencial del cobrador se encuentra inactiva o revocada.");
            }

            if (credential.ExpiresAt.HasValue && credential.ExpiresAt.Value <= DateTime.UtcNow)
            {
                credential.Expire();
                _repository.Update(credential);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "La credencial ha expirado.");
            }

            // 5. Validar o registrar vinculación física (Device Binding) a nivel lógico (InstallationId)
            if (credential.InstallationId.HasValue)
            {
                if (credential.InstallationId.Value != request.InstallationId)
                {
                    return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "Acceso denegado: Esta credencial ya está vinculada a otra instalación.");
                }
            }
            else
            {
                // En el primer inicio de sesión, vinculamos esta credencial con el InstallationId
                credential.Use(request.InstallationId, request.DeviceName, request.DeviceModel, request.Platform, request.AppVersion, request.AppBuildNumber);
                _repository.Update(credential);
            }

            // 6. Cargar el usuario asociado y validar estado activo
            var user = await _userRepository.FindByIdWithRolesAsync(credential.UserId);
            if (user == null || !user.IsActive || user.IsDeleted)
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "El usuario asociado a este cobrador está inactivo o no existe.");
            }

            // 7. Validar que el usuario tenga asignado el rol de cobrador "Collector"
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            if (!roles.Contains("Collector"))
            {
                return Result<LoginApkResult>.Failure(ResultErrorType.Unauthorized, "Acceso denegado: El usuario no posee el rol de cobrador (Collector).");
            }

            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // Si es posterior al primer login pero actualiza metadatos (e.g. last used at), lo guardamos:
            if (credential.InstallationId.HasValue)
            {
                credential.Use(request.InstallationId, request.DeviceName, request.DeviceModel, request.Platform, request.AppVersion, request.AppBuildNumber);
                _repository.Update(credential);
            }

            // 8. Gestionar la sesión única activa del cobrador (Revocar previas)
            await _sessionRepository.RevokeAllUserSessionsAsync(user.Id);

            var sessionId = Guid.NewGuid();
            var expiresAt = DateTime.UtcNow.AddHours(8); // Expiración estándar de sesión de 8 horas

            var newSession = new UserSession(
                Guid.NewGuid(),
                user.Id,
                sessionId,
                expiresAt
            );
            await _sessionRepository.AddAsync(newSession);
            await _sessionRepository.SaveChangesAsync();

            // 9. Confirmar cambios globales
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 10. Generar token JWT firmado
            var (token, tokenExpiresAt) = _tokenGenerator.Generate(user, roles, permissions, sessionId);

            var resultPayload = new LoginApkResult(
                AccessToken: token,
                ExpiresAt:   tokenExpiresAt,
                FullName:    user.FullName,
                Email:       user.Email,
                Role:        "Collector",
                Permissions: permissions
            );

            return Result<LoginApkResult>.Success(resultPayload);
        }
    }
}
