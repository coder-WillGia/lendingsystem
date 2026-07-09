using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.UpdateCollector;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using FluentValidation;

namespace LendingSystem.WebApi.Modules.Collectors.Api
{
    public class UpdateCollectorEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/v1/tenant/collectors/{id:guid}", Handle)
               .WithName("UpdateCollector")
               .WithTags("Collectors")
               .RequirePermission("collectors.manage")
               .WithSummary("Actualiza la información y el estado de un cobrador existente.")
               .Produces<UpdateCollectorResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status404NotFound)
               .Produces(StatusCodes.Status409Conflict);
        }

        private static async Task<IResult> Handle(
            Guid id,
            [FromBody] UpdateCollectorRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            IValidator<UpdateCollectorCommand> validator,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var command = new UpdateCollectorCommand(
                TenantId:    tenantId,
                CollectorId: id,
                FullName:    request.FullName,
                Email:       request.Email,
                PhoneNumber: request.PhoneNumber,
                IsActive:    request.IsActive
            );

            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.ValidationError => Results.BadRequest(new { Message = result.ErrorMessage }),
                ResultErrorType.Conflict        => Results.Conflict(new { Message = result.ErrorMessage }),
                ResultErrorType.NotFound        => Results.NotFound(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized    => Results.Unauthorized(),
                _                               => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }

        // IMPORTANTE PARA EL FRONTEND: Todos los campos del cobrador son obligatorios para enviar al modificar. No enviar campos vacíos.
        private sealed record UpdateCollectorRequest(
            string FullName,
            string Email,
            string PhoneNumber,
            bool IsActive
        );
    }
}
