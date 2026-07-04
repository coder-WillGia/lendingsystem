using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Users.Application.CreateTenantUser;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Users.Api
{
    public sealed class CreateTenantUserEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/users", Handle)
               .WithName("CreateTenantUser")
               .WithTags("TenantUsers")
               .RequirePermission("tenant.users.create") // Secured via policy (Tenant Admin only)
               .Produces(StatusCodes.Status201Created)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            CreateTenantUserRequest request,
            ClaimsPrincipal claimsPrincipal,
            ISender sender,
            FluentValidation.IValidator<CreateTenantUserCommand> validator)
        {
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? claimsPrincipal.FindFirst("sub")?.Value;

            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(request.RoleId) || !Guid.TryParse(request.RoleId, out var roleIdGuid))
            {
                return Results.BadRequest(new { Message = "El rol seleccionado no es válido o no está activo." });
            }

            var command = new CreateTenantUserCommand(
                request.FullName ?? string.Empty,
                request.Email ?? string.Empty,
                request.Password ?? string.Empty,
                roleIdGuid,
                userId
            );

            var validationResult = await validator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            try
            {
                var newUserId = await sender.Send(command);
                return Results.Created($"/api/v1/users/{newUserId}", new { Id = newUserId });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Results.Json(new { Message = ex.Message }, statusCode: StatusCodes.Status403Forbidden);
            }
        }

        private sealed record CreateTenantUserRequest(
            string FullName,
            string Email,
            string Password,
            string RoleId
        );
    }
}
