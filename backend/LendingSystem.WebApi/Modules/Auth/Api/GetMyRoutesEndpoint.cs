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
    public sealed class GetMyRoutesEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/auth/routes", Handle)
               .WithName("GetMyRoutes")
               .WithTags("Auth")
               .RequireAuthorization() // Protegido mediante JWT
               .Produces<System.Collections.Generic.List<RouteDto>>(StatusCodes.Status200OK)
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

            var user = await userRepository.FindByIdWithRolesAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Results.Unauthorized();
            }

            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            var routes = await routeRepository.GetRoutesByPermissionsAsync(permissions);

            var response = routes.Select(r => new RouteDto(r.Path, r.Name, r.IsLanding)).ToList();
            return Results.Ok(response);
        }

        private sealed record RouteDto(string Path, string Name, bool IsLanding);
    }
}
