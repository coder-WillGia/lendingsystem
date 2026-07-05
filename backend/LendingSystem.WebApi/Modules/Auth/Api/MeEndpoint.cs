using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.WebApi.Modules.Shared.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class MeEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/auth/me", Handle)
               .WithName("GetMe")
               .WithTags("Auth")
               .RequireAuthorization() // Valida automáticamente la cookie a través del middleware JWT
               .Produces<MeResponse>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized);
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal claimsPrincipal,
            IUserRepository userRepository,
            IRbacRouteRepository routeRepository)
        {
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                              ?? claimsPrincipal.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            // Buscar datos actualizados del usuario e incluir roles y permisos
            var user = await userRepository.FindByIdWithRolesAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Results.Unauthorized();
            }

            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // Cargar rutas permitidas dinámicamente
            var routes = await routeRepository.GetRoutesByPermissionsAsync(permissions);
            var landingRoute = routes.FirstOrDefault(r => r.IsLanding)?.Path ?? "/dashboard";

            var response = new MeResponse(
                UserId:              user.Id,
                FullName:            user.FullName,
                Email:               user.Email,
                TenantId:            user.TenantId,
                Role:                roles.FirstOrDefault() ?? "",
                Permissions:         permissions,
                DefaultLandingRoute: landingRoute,
                Routes:              routes.Select(r => new RouteDto(r.Path, r.Name, r.IsLanding)).ToList()
            );

            return Results.Ok(response);
        }

        private sealed record RouteDto(string Path, string Name, bool IsLanding);
        private sealed record MeResponse(
            Guid UserId,
            string FullName,
            string Email,
            Guid? TenantId,
            string Role,
            System.Collections.Generic.List<string> Permissions,
            string DefaultLandingRoute,
            System.Collections.Generic.List<RouteDto> Routes
        );
    }
}
