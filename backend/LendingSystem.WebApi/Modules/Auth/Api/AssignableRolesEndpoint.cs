using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Application.GetAssignableRoles;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class AssignableRolesEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/auth/assignable-roles", Handle)
               .WithName("GetAssignableRoles")
               .WithTags("Auth")
               .RequireAnyPermission("platform.users.manage", "tenant.roles.assign")
               .Produces<List<AssignableRoleResponse>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal claimsPrincipal,
            ISender sender)
        {
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? claimsPrincipal.FindFirst("sub")?.Value;

            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            var query = new GetAssignableRolesQuery(userId);
            var response = await sender.Send(query);
            return Results.Ok(response);
        }
    }
}
