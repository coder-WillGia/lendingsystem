using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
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
        private readonly IUserSessionRepository _sessionRepository;

        public LoginCommandHandler(
            IUserRepository userRepository,
            ITokenGenerator tokenGenerator,
            IPasswordHasherService passwordHasher,
            IRbacRouteRepository routeRepository,
            IUserSessionRepository sessionRepository)
        {
            _userRepository    = userRepository;
            _tokenGenerator    = tokenGenerator;
            _passwordHasher    = passwordHasher;
            _routeRepository   = routeRepository;
            _sessionRepository = sessionRepository;
        }

        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // 1. Find user by email
            var user = await _userRepository.FindByEmailAsync(request.Email)
                ?? throw new UnauthorizedAccessException("Las credenciales proporcionadas son incorrectas.");

            // 2. Check account is active
            if (!user.IsActive)
                throw new UnauthorizedAccessException("Las credenciales proporcionadas son incorrectas.");

            // 3. Verify password via hexagonal port
            if (!_passwordHasher.Verify(user.PasswordHash, request.Password))
                throw new UnauthorizedAccessException("Las credenciales proporcionadas son incorrectas.");

            // 4. Collect roles and permissions
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // 5. Manage single active session (Revoke old ones)
            await _sessionRepository.RevokeAllUserSessionsAsync(user.Id);

            var sessionId = Guid.NewGuid();
            // Default 8-hour expiration
            var expiresAt = DateTime.UtcNow.AddHours(8);

            var newSession = new UserSession(
                Guid.NewGuid(),
                user.Id,
                sessionId,
                expiresAt
            );
            await _sessionRepository.AddAsync(newSession);
            await _sessionRepository.SaveChangesAsync();

            // 6. Generate JWT via hexagonal port passing sessionId as JTI
            var (token, tokenExpiresAt) = _tokenGenerator.Generate(user, roles, permissions, sessionId);

            // 7. Load dynamic routes from DB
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
                ExpiresAt:           tokenExpiresAt
            );
        }
    }
}
