using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases.GetCustomerDetail;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public class GetCustomerDetailEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/customers/{id:guid}", Handle)
               .WithName("GetCustomerDetail")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .WithSummary("Obtiene los datos detallados de un cliente específico por su ID.")
               .Produces<CustomerDetailDto>(StatusCodes.Status200OK)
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
            // Resolver tenant_id del usuario logueado
            var tenantIdClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            var query = new GetCustomerDetailQuery(tenantId, id);
            var customer = await mediator.Send(query, ct);

            if (customer == null)
            {
                return Results.NotFound(new { Message = "El cliente solicitado no existe o pertenece a otra empresa." });
            }

            return Results.Ok(customer);
        }
    }
}
