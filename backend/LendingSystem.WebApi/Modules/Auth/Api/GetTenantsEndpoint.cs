using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Application.GetTenants;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class GetTenantsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/superadmin/tenants", Handle)
                .WithName("GetTenants")
                .WithTags("SuperAdmin")
                .RequirePermission("platform.tenants.manage");
        }

        private static async Task<IResult> Handle(ISender sender)
        {
            var query = new GetTenantsWithAdminsQuery();
            var response = await sender.Send(query);
            return Results.Ok(response);
        }
    }
}
