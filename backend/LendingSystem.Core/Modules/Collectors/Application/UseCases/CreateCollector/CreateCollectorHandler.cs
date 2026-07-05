using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed class CreateCollectorHandler : IRequestHandler<CreateCollectorCommand, Result<CreateCollectorResult>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ICollectorRepository _collectorRepository;
        private readonly ICollectorAppCredentialRepository _credentialRepository;
        private readonly ICredentialHasher _credentialHasher;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCollectorHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            ICollectorRepository collectorRepository,
            ICollectorAppCredentialRepository credentialRepository,
            ICredentialHasher credentialHasher,
            IPasswordHasherService passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _collectorRepository = collectorRepository;
            _credentialRepository = credentialRepository;
            _credentialHasher = credentialHasher;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CreateCollectorResult>> Handle(CreateCollectorCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "El nombre del cobrador es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "El correo electrónico es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.ValidationError, "El número de teléfono es obligatorio.");
            }

            // 2. Validar correo duplicado en la base de datos global
            if (await _userRepository.ExistsByEmailAsync(request.Email))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.Conflict, $"El correo electrónico '{request.Email}' ya está registrado.");
            }

            // 3. Validar teléfono duplicado para el Tenant
            if (await _collectorRepository.ExistsByPhoneNumberAsync(request.TenantId, request.PhoneNumber, cancellationToken))
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.Conflict, $"El número de teléfono '{request.PhoneNumber}' ya está registrado para otro cobrador de esta empresa.");
            }

            // 4. Cargar rol "Collector"
            var collectorRole = await _roleRepository.FindByNameAsync("Collector");
            if (collectorRole == null)
            {
                return Result<CreateCollectorResult>.Failure(ResultErrorType.NotFound, "El rol de cobrador (Collector) no está configurado en el sistema.");
            }

            // 5. Crear usuario (User) con clave aleatoria inútil
            string randomPassword = Guid.NewGuid().ToString("N");
            string passwordHash = _passwordHasher.Hash(randomPassword);
            var userId = Guid.NewGuid();

            var user = new User(
                id: userId,
                tenantId: request.TenantId,
                fullName: request.FullName,
                email: request.Email,
                passwordHash: passwordHash
            );

            // Asignar el rol Collector
            user.AssignRole(collectorRole.Id);

            // 6. Crear cobrador (Collector)
            var collector = new Collector(
                tenantId: request.TenantId,
                userId: userId,
                phoneNumber: request.PhoneNumber
            );

            // 7. Generar credencial APK preautorizada
            byte[] randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            string secureRandom = Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            string credentialPlainText = $"LSC_live_{secureRandom}";
            string credentialPrefix = credentialPlainText.Substring(0, 16);

            // Encriptar credencial usando HMAC-SHA256
            string credentialHash = _credentialHasher.HashCredential(credentialPlainText);

            var credential = new CollectorAppCredential(
                id: Guid.NewGuid(),
                collectorId: collector.Id,
                userId: userId,
                tenantId: request.TenantId,
                credentialHash: credentialHash,
                credentialPrefix: credentialPrefix,
                createdByUserId: request.CreatedByUserId
            );

            // 8. Guardar todo en una única transacción
            await _userRepository.AddAsync(user);
            await _collectorRepository.AddAsync(collector, cancellationToken);
            await _credentialRepository.AddAsync(credential, cancellationToken);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new CreateCollectorResult(
                CollectorId:          collector.Id,
                UserId:               userId,
                FullName:             user.FullName,
                Email:                user.Email,
                PhoneNumber:          collector.PhoneNumber,
                CredentialPlainText:  credentialPlainText,
                CredentialPrefix:     credentialPrefix
            );

            return Result<CreateCollectorResult>.Success(resultPayload);
        }
    }
}
