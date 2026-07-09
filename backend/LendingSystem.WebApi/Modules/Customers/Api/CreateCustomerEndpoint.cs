using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases;
using LendingSystem.Core.Modules.Customers.Application.UseCases.CreateCustomer;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed class CreateCustomerEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/customers", Handle)
               .WithName("CreateCustomer")
               .WithTags("Customers")
               .RequirePermission("customers.create") // Autorización vía políticas
               .Produces<CreateCustomerResult>(StatusCodes.Status201Created)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden)
               .Produces(StatusCodes.Status409Conflict);
        }

        private static async Task<IResult> Handle(
            [FromBody] CreateCustomerRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            FluentValidation.IValidator<CreateCustomerCommand> validator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde los claims del usuario autenticado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar el Tenant del usuario autenticado." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Construir el comando
            var command = new CreateCustomerCommand(
                TenantId:     tenantId,
                Name:         request.Name,
                PhoneNumber:  request.PhoneNumber,
                BusinessName: request.BusinessName,
                NationalId:   request.NationalId,
                Latitude:     request.Latitude,
                Longitude:    request.Longitude
            );

            // 3. Validar formatos e inputs usando FluentValidation
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            // 4. Invocar al caso de uso
            var result = await mediator.Send(command, ct);

            // 5. Traducir el resultado tipado a códigos HTTP
            if (result.IsSuccess)
            {
                return Results.Created($"/api/v1/tenant/customers/{result.Value!.Id}", result.Value);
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

        // IMPORTANTE PARA EL FRONTEND: Todos los campos del cliente son obligatorios y no se pueden enviar vacíos.
        // BusinessName es opcional pero si se envía debe tener valor o null. Latitude/Longitude son numéricos obligatorios.
        private sealed record CreateCustomerRequest(
            string Name,
            string PhoneNumber,
            string? BusinessName,
            string NationalId,
            double Latitude,
            double Longitude
        );
    }
}
