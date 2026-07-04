using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Policies;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Users.Application.CreateTenantUser
{
    public sealed class CreateTenantUserCommandHandler : IRequestHandler<CreateTenantUserCommand, Guid>
    {
        private readonly IUserRepository        _userRepository;
        private readonly IRoleRepository        _roleRepository;
        private readonly IRoleAssignmentPolicy  _roleAssignmentPolicy;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly ITenantProvider        _tenantProvider;
        private readonly IUnitOfWork            _unitOfWork;

        public CreateTenantUserCommandHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IRoleAssignmentPolicy roleAssignmentPolicy,
            IPasswordHasherService passwordHasher,
            ITenantProvider tenantProvider,
            IUnitOfWork unitOfWork)
        {
            _userRepository       = userRepository;
            _roleRepository       = roleRepository;
            _roleAssignmentPolicy = roleAssignmentPolicy;
            _passwordHasher       = passwordHasher;
            _tenantProvider       = tenantProvider;
            _unitOfWork           = unitOfWork;
        }

        public async Task<Guid> Handle(CreateTenantUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Resolve current user's TenantId from JWT securely
            var tenantId = _tenantProvider.GetTenantId()
                ?? throw new InvalidOperationException("No se pudo identificar la empresa del administrador.");

            // 2. Fetch current user from database to resolve their roles (secure and fresh)
            var currentUser = await _userRepository.FindByIdWithRolesAsync(request.CurrentUserId)
                ?? throw new UnauthorizedAccessException("Usuario actual no encontrado.");

            var currentUserRoleIds = currentUser.UserRoles.Select(ur => ur.RoleId).ToList();

            // 3. Validate role assignment permission using policy (which queries rbac_role_assignments)
            if (!await _roleAssignmentPolicy.CanAssignRoleAsync(currentUserRoleIds, request.RoleId))
            {
                throw new UnauthorizedAccessException("No tienes permisos para asignar este rol.");
            }

            // 4. Validate duplicate email
            if (await _userRepository.ExistsByEmailAsync(request.Email))
            {
                throw new InvalidOperationException($"El correo electrónico '{request.Email}' ya está registrado.");
            }

            // 5. Validate target role existence
            var role = await _roleRepository.FindByIdAsync(request.RoleId)
                ?? throw new InvalidOperationException("El rol seleccionado no es válido o no está activo.");

            // 6. Instantiate user
            var userId = Guid.NewGuid();
            var passwordHash = _passwordHasher.Hash(request.Password);
            var newUser = new User(
                userId,
                tenantId, // Auto-resolved
                request.FullName,
                request.Email,
                passwordHash
            );

            // 7. Assign role
            newUser.AssignRole(role.Id);

            // 8. Persist
            await _userRepository.AddAsync(newUser);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return userId;
        }
    }
}
