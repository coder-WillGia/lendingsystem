using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.DeleteCustomer;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public class DeleteCustomerEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/v1/tenant/customers/{id:guid}", Handle)
               .WithName("DeleteCustomer")
               .WithTags("Customers")
               .RequirePermission("customers.update") // Reutiliza el permiso de edición asignado al Admin
               .WithSummary("Elimina lógicamente a un cliente por su ID.")
               .Produces(StatusCodes.Status204NoContent)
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
            // Resolver tenant_id desde claims
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var command = new DeleteCustomerCommand(tenantId, id);
            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.NoContent();
            }

            return result.ErrorType switch
            {
                ResultErrorType.NotFound     => Results.NotFound(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized => Results.Unauthorized(),
                _                            => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }
    }
}
