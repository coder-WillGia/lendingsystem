using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Application.Services;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.Collectors.Application.Services
{
    public sealed class CollectorProvisioningService : ICollectorProvisioningService
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ICollectorRepository _collectorRepository;
        private readonly IPasswordGenerator _passwordGenerator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICashBoxSettingsRepository _cashBoxSettingsRepository;

        public CollectorProvisioningService(
            ITenantRepository tenantRepository,
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            ICollectorRepository collectorRepository,
            IPasswordGenerator passwordGenerator,
            IUnitOfWork unitOfWork,
            ICashBoxSettingsRepository cashBoxSettingsRepository)
        {
            _tenantRepository = tenantRepository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _collectorRepository = collectorRepository;
            _passwordGenerator = passwordGenerator;
            _unitOfWork = unitOfWork;
            _cashBoxSettingsRepository = cashBoxSettingsRepository;
        }

        public async Task<Result<CreateCollectorResult>> ProvisionCollectorAsync(
            Guid tenantId,
            string fullName,
            string email,
            string phoneNumber,
            Guid? createdByUserId,
            CancellationToken ct)
        {
            // 1. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "El nombre del cobrador es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(email))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "El correo electrónico es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "El número de teléfono es obligatorio.");
            }

            // 2. Validar que el Tenant exista y esté activo
            var tenant = await _tenantRepository.FindByIdAsync(tenantId);
            if (tenant == null)
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.NotFound, "La empresa (Tenant) especificada no existe.");
            }
            if (!tenant.IsActive)
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "La empresa (Tenant) se encuentra inactiva.");
            }

            // 3. Buscar si existe el User o el Collector (incluyendo eliminados lógicamente)
            var existingUser = await _userRepository.FindByEmailIncludingDeletedAsync(email);
            var existingCollectorByPhone = await _collectorRepository.GetByPhoneNumberIncludingDeletedAsync(tenantId, phoneNumber, ct);

            // Intentar obtener el perfil de cobrador asociado al usuario encontrado
            var existingCollector = existingUser != null 
                ? await _collectorRepository.GetByUserIdIncludingDeletedAsync(existingUser.Id, ct) 
                : null;

            var targetCollector = existingCollector ?? existingCollectorByPhone;
            var targetUser = existingUser ?? (existingCollectorByPhone != null ? existingCollectorByPhone.User : null);

            // Si alguno ya existe físicamente en la BD
            if (targetUser != null || targetCollector != null)
            {
                // Determinar si están eliminados para restaurarlos, o si están activos para dar error
                var isUserDeleted = targetUser?.IsDeleted ?? true;
                var isCollectorDeleted = targetCollector?.IsDeleted ?? true;

                if (!isUserDeleted || !isCollectorDeleted)
                {
                    // Si están activos, arrojamos el conflicto clásico
                    if (existingUser != null && !existingUser.IsDeleted)
                    {
                        return Result<CreateCollectorResult>.Failure(ResultErrorType.Conflict, $"El correo electrónico '{email}' ya se encuentra registrado por otro usuario activo.");
                    }
                    else
                    {
                        return Result<CreateCollectorResult>.Failure(ResultErrorType.Conflict, $"El número de teléfono '{phoneNumber}' ya se encuentra registrado por otro cobrador activo.");
                    }
                }

                // SI ESTABAN ELIMINADOS LÓGICAMENTE: ¡Los restauramos automáticamente en una transacción!
                var collectorRoleToAssign = await _roleRepository.FindByCodeAsync(Role.CollectorRoleCode);
                if (collectorRoleToAssign == null)
                {
                    return Result<CreateCollectorResult>.Failure(ResultErrorType.NotFound, "El rol de cobrador (Collector) no está configurado en el sistema.");
                }

                // Determinar si ya tenía credenciales móviles registradas históricamente
                var hasCredentials = targetCollector != null && await _collectorRepository.HasDeviceCredentialsAsync(targetCollector.Id, ct);

                await _unitOfWork.BeginTransactionAsync(ct);
                try
                {
                    // Restaurar y reactivar usuario
                    if (targetUser != null)
                    {
                        targetUser.UndoDelete();
                        if (hasCredentials)
                        {
                            targetUser.Activate();
                        }
                        else
                        {
                            targetUser.Deactivate();
                        }
                        targetUser.UpdateProfile(fullName, email);
                        
                        // Asegurar el rol
                        var hasRole = false;
                        foreach (var ur in targetUser.UserRoles)
                        {
                            if (ur.RoleId == collectorRoleToAssign.Id) hasRole = true;
                        }
                        if (!hasRole)
                        {
                            targetUser.AssignRole(collectorRoleToAssign.Id);
                        }
                    }

                    // Restaurar y reactivar cobrador
                    if (targetCollector != null)
                    {
                        targetCollector.UndoDelete();
                        if (hasCredentials)
                        {
                            targetCollector.Activate();
                        }
                        else
                        {
                            targetCollector.Deactivate();
                        }
                        
                        // Modificar el teléfono
                        var phoneProp = typeof(Collector).GetProperty(nameof(Collector.PhoneNumber));
                        phoneProp?.SetValue(targetCollector, phoneNumber);
                    }

                    await _unitOfWork.CommitTransactionAsync(ct);

                    var restoredPayload = new CreateCollectorResult(
                        Collector: new CollectorDto(
                            Id: targetCollector?.Id ?? Guid.Empty,
                            UserId: targetUser?.Id ?? Guid.Empty,
                            TenantId: tenantId,
                            FullName: targetUser?.FullName ?? "Sin nombre",
                            Email: targetUser?.Email ?? "",
                            PhoneNumber: targetCollector?.PhoneNumber ?? "",
                            Role: Role.CollectorRoleCode,
                            Status: hasCredentials ? "Active" : "Inactive",
                            CreatedAt: targetCollector?.CreatedAt ?? DateTime.UtcNow,
                            PasswordHash: targetUser?.PasswordHash ?? "",
                            SessionId: null
                        )
                    );

                    return Result<CreateCollectorResult>.Success(restoredPayload);
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync(ct);
                    var detailedError = ex.InnerException != null 
                        ? $"{ex.Message} -> DETALLE: {ex.InnerException.Message}" 
                        : ex.Message;
                    return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, $"Error al restaurar cobrador: {detailedError}");
                }
            }

            // 5. Cargar rol "Collector" mediante la constante de dominio estable del código de rol
            var collectorRole = await _roleRepository.FindByCodeAsync(Role.CollectorRoleCode);
            if (collectorRole == null)
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.NotFound, "El rol de cobrador (Collector) no está configurado en el sistema.");
            }

            // --- INICIAR TRANSACCIÓN ÚNICA ---
            await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                // 6. Crear el usuario (User) con clave aleatoria segura generada criptográficamente
                string passwordHash = _passwordGenerator.GenerateSecurePasswordHash();
                var userId = Guid.NewGuid();

                var user = new User(
                    id: userId,
                    tenantId: tenantId,
                    fullName: fullName,
                    email: email,
                    passwordHash: passwordHash
                );

                // Asignar el rol Collector
                user.AssignRole(collectorRole.Id);

                // 7. Crear el perfil de Cobrador (Collector)
                var collector = new Collector(
                    tenantId: tenantId,
                    userId: userId,
                    phoneNumber: phoneNumber
                );

                // 8. Persistir cambios en repositorios
                await _userRepository.AddAsync(user);
                await _collectorRepository.AddAsync(collector, ct);

                // Guardar cambios intermedios para que exista el Cobrador antes de asociar su sesión de caja
                await _unitOfWork.SaveChangesAsync(ct);

                // 9. Leer monto de apertura configurado para el tenant
                var cashSettings = await _cashBoxSettingsRepository.GetByTenantIdAsync(tenantId, ct);
                decimal openingAmount = cashSettings?.DefaultOpeningAmount ?? 500m;

                // 10. Crear sesion de caja inicial para el cobrador recien creado
                var initialSession = new CollectorCashSession(tenantId, collector.Id, openingAmount);
                _cashBoxSettingsRepository.AddCashSession(initialSession);

                // Guardar y consolidar transaccion
                await _unitOfWork.CommitTransactionAsync(ct);

                var resultPayload = new CreateCollectorResult(
                    Collector: new CollectorDto(
                        Id: collector.Id,
                        UserId: userId,
                        TenantId: tenantId,
                        FullName: user.FullName,
                        Email: user.Email,
                        PhoneNumber: collector.PhoneNumber,
                        Role: Role.CollectorRoleCode,
                        Status: "Active",
                        CreatedAt: collector.CreatedAt,
                        PasswordHash: passwordHash,
                        SessionId: null
                    )
                );

                return Result<CreateCollectorResult>.Success(resultPayload);
            }
            catch (Exception ex)
            {
                // En caso de cualquier error, hacer rollback completo
                await _unitOfWork.RollbackTransactionAsync(ct);
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, $"Error al aprovisionar el cobrador: {ex.Message}");
            }
        }
    }
}
