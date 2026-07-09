using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.GetCollectorDetail;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Collectors.Api
{
    public class GetCollectorDetailEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/collectors/{id:guid}", Handle)
               .WithName("GetCollectorDetail")
               .WithTags("Collectors")
               .RequirePermission("collectors.manage")
               .WithSummary("Obtiene los datos detallados de un cobrador por su ID.")
               .Produces<CollectorDetailDto>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status404NotFound);
        }

        private static async Task<IResult> Handle(
            Guid id,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            var tenantIdClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            var result = await mediator.Send(new GetCollectorDetailQuery(tenantId, id), ct);
            if (result == null)
            {
                return Results.NotFound(new { Message = "El cobrador solicitado no existe o pertenece a otra empresa." });
            }

            return Results.Ok(result);
        }
    }
}
