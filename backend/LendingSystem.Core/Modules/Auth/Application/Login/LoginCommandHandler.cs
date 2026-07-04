using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.Login
{
    public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IUserRepository        _userRepository;
        private readonly ITokenGenerator        _tokenGenerator;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IRbacRouteRepository   _routeRepository;

        public LoginCommandHandler(
            IUserRepository userRepository,
            ITokenGenerator tokenGenerator,
            IPasswordHasherService passwordHasher,
            IRbacRouteRepository routeRepository)
        {
            _userRepository  = userRepository;
            _tokenGenerator  = tokenGenerator;
            _passwordHasher  = passwordHasher;
            _routeRepository = routeRepository;
        }

        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // 1. Find user by email
            var user = await _userRepository.FindByEmailAsync(request.Email)
                ?? throw new UnauthorizedAccessException("Las credenciales proporcionadas son incorrectas.");

            // 2. Check account is active
            if (!user.IsActive)
                throw new UnauthorizedAccessException("Las credenciales proporcionadas son incorrectas.");

            // 3. Verify password via hexagonal port (no Identity reference in Core)
            if (!_passwordHasher.Verify(user.PasswordHash, request.Password))
                throw new UnauthorizedAccessException("Las credenciales proporcionadas son incorrectas.");

            // 4. Collect roles and permissions from navigation properties
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // 5. Generate JWT via hexagonal port
            var (token, expiresAt) = _tokenGenerator.Generate(user, roles, permissions);

            // 6. Load dynamic routes from DB based on user permissions (zero hardcoded paths)
            var routes = await _routeRepository.GetRoutesByPermissionsAsync(permissions);
            var landingRoute = routes.FirstOrDefault(r => r.IsLanding)?.Path ?? "/dashboard";

            return new LoginResponse(
                Token:               token,
                FullName:            user.FullName,
                Email:               user.Email,
                UserId:              user.Id,
                TenantId:            user.TenantId,
                Role:                roles.FirstOrDefault() ?? "",
                Permissions:         permissions,
                DefaultLandingRoute: landingRoute,
                Routes:              routes.Select(r => new RouteDto(r.Path, r.Name, r.IsLanding)).ToList(),
                ExpiresAt:           expiresAt
            );
        }
    }
}
