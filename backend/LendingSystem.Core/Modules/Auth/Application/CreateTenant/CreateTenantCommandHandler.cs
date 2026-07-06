using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.CreateTenant
{
    public sealed class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, Guid>
    {
        private readonly ITenantRepository     _tenantRepository;
        private readonly IUserRepository       _userRepository;
        private readonly IRoleRepository       _roleRepository;
        private readonly ICollectorRepository  _collectorRepository;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IUnitOfWork            _unitOfWork;

        public CreateTenantCommandHandler(
            ITenantRepository tenantRepository,
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            ICollectorRepository collectorRepository,
            IPasswordHasherService passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _tenantRepository = tenantRepository;
            _userRepository   = userRepository;
            _roleRepository   = roleRepository;
            _collectorRepository = collectorRepository;
            _passwordHasher   = passwordHasher;
            _unitOfWork       = unitOfWork;
        }

        public async Task<Guid> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
        {
            // 1. Check if RUC is already registered (global validation)
            if (await _tenantRepository.ExistsByRucAsync(request.Ruc))
            {
                throw new InvalidOperationException($"El RUC '{request.Ruc}' ya se encuentra registrado.");
            }

            // 2. Check if Admin Email is already registered (global validation)
            if (await _userRepository.ExistsByEmailAsync(request.AdminEmail))
            {
                throw new InvalidOperationException($"El correo electrónico '{request.AdminEmail}' ya está registrado.");
            }

            // 3. Find the "Admin" role in database
            var adminRole = await _roleRepository.FindByNameAsync("Admin")
                ?? throw new InvalidOperationException("El rol 'Admin' no se encuentra configurado en el sistema.");

            // 4. Instantiate the Tenant (Company)
            var tenantId = Guid.NewGuid();
            var tenant = new Tenant(
                tenantId,
                request.TenantName,
                request.BusinessName,
                request.Ruc
            );

            // 5. Instantiate the User (Admin) linked to the new Tenant
            var userId = Guid.NewGuid();
            var passwordHash = _passwordHasher.Hash(request.AdminPassword);
            var adminUser = new User(
                userId,
                tenantId, // Linked atomically
                request.AdminFullName,
                request.AdminEmail,
                passwordHash
            );

            // 6. Assign the "Admin" role using the DDD Aggregate Root method
            adminUser.AssignRole(adminRole.Id);

            // 7. Create the Administrative Collector ("Oficina Central")
            var officeCollector = new Collector(
                tenantId,
                userId, // Linked to the initial Admin user
                "000000000", // dummy phone
                isOfficeBox: true
            );

            // 8. Persist all entities under a single transaction
            await _tenantRepository.AddAsync(tenant);
            await _userRepository.AddAsync(adminUser);
            await _collectorRepository.AddAsync(officeCollector, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return tenantId;
        }
    }
}
