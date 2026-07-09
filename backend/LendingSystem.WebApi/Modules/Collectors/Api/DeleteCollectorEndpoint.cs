using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.DeleteCollector;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Collectors.Api
{
    public class DeleteCollectorEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/v1/tenant/collectors/{id:guid}", Handle)
               .WithName("DeleteCollector")
               .WithTags("Collectors")
               .RequirePermission("collectors.manage")
               .WithSummary("Elimina lógicamente a un cobrador y su cuenta de usuario asociada.")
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
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var command = new DeleteCollectorCommand(tenantId, id);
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
