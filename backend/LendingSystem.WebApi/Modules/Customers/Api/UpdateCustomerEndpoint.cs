using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.UpdateCustomer;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using FluentValidation;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public class UpdateCustomerEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/v1/tenant/customers/{id:guid}", Handle)
               .WithName("UpdateCustomer")
               .WithTags("Customers")
               .RequirePermission("customers.update")
               .WithSummary("Actualiza los datos de un cliente existente por su ID.")
               .Produces<UpdateCustomerResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status404NotFound)
               .Produces(StatusCodes.Status409Conflict);
        }

        private static async Task<IResult> Handle(
            Guid id,
            [FromBody] UpdateCustomerRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            IValidator<UpdateCustomerCommand> validator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde claims
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Construir el comando
            var command = new UpdateCustomerCommand(
                TenantId:     tenantId,
                CustomerId:   id,
                Name:         request.Name,
                PhoneNumber:  request.PhoneNumber,
                BusinessName: request.BusinessName,
                NationalId:   request.NationalId,
                Latitude:     request.Latitude,
                Longitude:    request.Longitude,
                IsActive:     request.IsActive
            );

            // 3. Validar Command
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            // 4. Invocar caso de uso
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

        // IMPORTANTE PARA EL FRONTEND: Todos los campos del cliente son obligatorios para enviar al modificar (PUT). No enviar campos vacíos.
        // BusinessName es opcional pero debe tener valor o null. Latitude/Longitude/IsActive son obligatorios.
        private sealed record UpdateCustomerRequest(
            string Name,
            string PhoneNumber,
            string? BusinessName,
            string NationalId,
            double Latitude,
            double Longitude,
            bool IsActive
        );
    }
}
