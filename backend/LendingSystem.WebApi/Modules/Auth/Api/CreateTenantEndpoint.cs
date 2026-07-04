using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Application.CreateTenant;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class CreateTenantEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/superadmin/tenants", Handle)
               .WithName("CreateTenant")
               .WithTags("SuperAdmin")
               .RequirePermission("platform.tenants.manage") // Restricts to global SuperAdmin users
               .Produces(StatusCodes.Status201Created)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            CreateTenantRequest request,
            ISender sender,
            FluentValidation.IValidator<CreateTenantCommand> validator)
        {
            var command = new CreateTenantCommand(
                request.TenantName ?? string.Empty,
                request.BusinessName ?? string.Empty,
                request.Ruc ?? string.Empty,
                request.AdminFullName ?? string.Empty,
                request.AdminEmail ?? string.Empty,
                request.AdminPassword ?? string.Empty
            );

            var validationResult = await validator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            try
            {
                var tenantId = await sender.Send(command);
                return Results.Created($"/api/v1/tenants/{tenantId}", new { Id = tenantId });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { Message = ex.Message });
            }
        }

        private sealed record CreateTenantRequest(
            string TenantName,
            string BusinessName,
            string Ruc,
            string AdminFullName,
            string AdminEmail,
            string AdminPassword
        );
    }
}
