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

namespace LendingSystem.Core.Modules.Users.Application.CreatePlatformUser
{
    public sealed class CreatePlatformUserCommandHandler : IRequestHandler<CreatePlatformUserCommand, Guid>
    {
        private readonly IUserRepository        _userRepository;
        private readonly ITenantRepository      _tenantRepository;
        private readonly IRoleRepository        _roleRepository;
        private readonly IRoleAssignmentPolicy  _roleAssignmentPolicy;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IUnitOfWork            _unitOfWork;

        public CreatePlatformUserCommandHandler(
            IUserRepository userRepository,
            ITenantRepository tenantRepository,
            IRoleRepository roleRepository,
            IRoleAssignmentPolicy roleAssignmentPolicy,
            IPasswordHasherService passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository       = userRepository;
            _tenantRepository     = tenantRepository;
            _roleRepository       = roleRepository;
            _roleAssignmentPolicy = roleAssignmentPolicy;
            _passwordHasher       = passwordHasher;
            _unitOfWork           = unitOfWork;
        }

        public async Task<Guid> Handle(CreatePlatformUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Fetch current user from database to resolve their roles (secure and fresh)
            var currentUser = await _userRepository.FindByIdWithRolesAsync(request.CurrentUserId)
                ?? throw new UnauthorizedAccessException("Usuario actual no encontrado.");

            var currentUserRoleIds = currentUser.UserRoles.Select(ur => ur.RoleId).ToList();

            // 2. Validate role assignment permission using policy (which queries rbac_role_assignments)
            if (!await _roleAssignmentPolicy.CanAssignRoleAsync(currentUserRoleIds, request.RoleId))
            {
                throw new UnauthorizedAccessException("No tienes permisos para asignar este rol.");
            }

            // 3. Validate tenant existence
            var tenant = await _tenantRepository.FindByIdAsync(request.TenantId)
                ?? throw new InvalidOperationException($"La empresa con ID '{request.TenantId}' no existe.");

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
                request.TenantId,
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
