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
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.Collectors.Application.Services
{
    public sealed class CollectorProvisioningService : ICollectorProvisioningService
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ICollectorRepository _collectorRepository;
        private readonly ICollectorAppCredentialRepository _credentialRepository;
        private readonly ICollectorCredentialGenerator _credentialGenerator;
        private readonly IPasswordGenerator _passwordGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public CollectorProvisioningService(
            ITenantRepository tenantRepository,
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            ICollectorRepository collectorRepository,
            ICollectorAppCredentialRepository credentialRepository,
            ICollectorCredentialGenerator credentialGenerator,
            IPasswordGenerator passwordGenerator,
            IUnitOfWork unitOfWork)
        {
            _tenantRepository = tenantRepository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _collectorRepository = collectorRepository;
            _credentialRepository = credentialRepository;
            _credentialGenerator = credentialGenerator;
            _passwordGenerator = passwordGenerator;
            _unitOfWork = unitOfWork;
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

            // 3. Validar correo duplicado en la base de datos
            if (await _userRepository.ExistsByEmailAsync(email))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.Conflict, $"El correo electrónico '{email}' ya está registrado.");
            }

            // 4. Validar teléfono duplicado para el Tenant
            if (await _collectorRepository.ExistsByPhoneNumberAsync(tenantId, phoneNumber, ct))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.Conflict, $"El número de teléfono '{phoneNumber}' ya está registrado para otro cobrador de esta empresa.");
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

                // 8. Generar credencial APK preautorizada usando el generador desacoplado
                var generatedCred = _credentialGenerator.Generate();

                var credential = new CollectorAppCredential(
                    id: Guid.NewGuid(),
                    collectorId: collector.Id,
                    userId: userId,
                    tenantId: tenantId,
                    credentialHash: generatedCred.Hash,
                    credentialPrefix: generatedCred.Prefix,
                    createdByUserId: createdByUserId
                );

                // 9. Persistir cambios en repositorios
                await _userRepository.AddAsync(user);
                await _collectorRepository.AddAsync(collector, ct);
                await _credentialRepository.AddAsync(credential, ct);

                // Guardar y consolidar transacción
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
                    ),
                    Credential: new CredentialDto(
                        Value: generatedCred.PlainText,
                        Prefix: generatedCred.Prefix,
                        Version: 1,
                        Status: "Active",
                        Hash: generatedCred.Hash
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
