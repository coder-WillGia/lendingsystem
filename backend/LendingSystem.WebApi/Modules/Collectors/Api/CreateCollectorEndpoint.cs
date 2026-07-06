using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.Collectors.Api
{
    public sealed class CreateCollectorEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/collectors", Handle)
               .WithName("CreateCollector")
               .WithTags("Collectors")
               .RequirePermission("collectors.manage")
               .Produces<CreateCollectorResult>(StatusCodes.Status201Created)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status409Conflict);
        }

        private static async Task<IResult> Handle(
            [FromBody] CreateCollectorRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            FluentValidation.IValidator<CreateCollectorCommand> validator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde claims (Admin autenticado)
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) del administrador autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Extraer user_id del creador desde claims
            var creatorClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? claimsPrincipal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(creatorClaim) || !Guid.TryParse(creatorClaim, out var creatorUserId))
            {
                return Results.Unauthorized();
            }

            var command = new CreateCollectorCommand(
                tenantId,
                request.FullName ?? string.Empty,
                request.Email ?? string.Empty,
                request.PhoneNumber ?? string.Empty,
                creatorUserId
            );

            // 3. Validar Command
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            var result = await mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                return Results.Created($"/api/v1/tenant/collectors/{result.Value!.Collector.Id}", result.Value);
            }

            return result.ErrorType switch
            {
                ResultErrorType.Conflict        => Results.Conflict(new { Message = result.ErrorMessage }),
                ResultErrorType.ValidationError => Results.BadRequest(new { Message = result.ErrorMessage }),
                ResultErrorType.NotFound        => Results.NotFound(new { Message = result.ErrorMessage }),
                ResultErrorType.Unauthorized    => Results.Json(new { Message = result.ErrorMessage }, statusCode: StatusCodes.Status403Forbidden),
                _                               => Results.BadRequest(new { Message = result.ErrorMessage })
            };
        }

        private sealed record CreateCollectorRequest(
            string FullName,
            string Email,
            string PhoneNumber
        );
    }
}
