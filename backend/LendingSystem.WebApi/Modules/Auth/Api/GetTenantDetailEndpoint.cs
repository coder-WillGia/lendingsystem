using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Application.GetTenants;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class GetTenantDetailEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/superadmin/tenants/{tenantId}", Handle)
                .WithName("GetTenantDetail")
                .WithTags("SuperAdmin")
                .RequirePermission("platform.tenants.manage");
        }

        private static async Task<IResult> Handle(string tenantId, ISender sender)
        {
            if (!Guid.TryParse(tenantId, out var tenantIdGuid))
            {
                return Results.BadRequest(new { Message = "La empresa seleccionada no es válida o no existe." });
            }

            var query = new GetTenantDetailQuery(tenantIdGuid);
            var response = await sender.Send(query);

            if (response == null)
            {
                return Results.NotFound(new { Message = "La empresa seleccionada no existe." });
            }

            return Results.Ok(response);
        }
    }
}
