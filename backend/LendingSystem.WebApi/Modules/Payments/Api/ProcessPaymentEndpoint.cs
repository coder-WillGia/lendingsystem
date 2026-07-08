using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Application.ProcessPayment;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Payments.Api
{
    public class ProcessPaymentEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/payments", Handle)
               .WithName("ProcessPayment")
               .WithTags("Payments")
               .RequirePermission("payments.create") // Protección por política de permisos del sistema
               .WithSummary("Registra un pago y amortiza las cuotas correspondientes.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromBody] ProcessPaymentRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            FluentValidation.IValidator<ProcessPaymentCommand> validator,
            CancellationToken ct)
        {
            // 1. Obtener User ID desde el token JWT
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                              ?? claimsPrincipal.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var currentUserId))
            {
                return Results.Unauthorized();
            }

            // 2. Resolver collector_id si es un cobrador autenticado
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            Guid? commandCollectorId = null;

            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedCollectorId))
            {
                commandCollectorId = parsedCollectorId;
            }

            var command = new ProcessPaymentCommand(
                LoanId: request.LoanId,
                CollectorId: commandCollectorId,
                CurrentUserId: currentUserId,
                InstallmentNumber: request.InstallmentNumber,
                Latitude: request.Latitude,
                Longitude: request.Longitude,
                Notes: request.Notes
            );

            // Validar usando FluentValidation
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            try
            {
                await mediator.Send(command, ct);
                return Results.Ok(new { Message = "Pago procesado y cuotas amortizadas con éxito." });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { Message = ex.Message });
            }
        }

        private sealed record ProcessPaymentRequest(
            Guid LoanId,
            int InstallmentNumber,
            double Latitude,
            double Longitude,
            string? Notes
        );
    }
}