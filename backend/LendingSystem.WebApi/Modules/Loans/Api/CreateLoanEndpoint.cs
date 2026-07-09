using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Application.CreateLoan;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using FluentValidation;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public class CreateLoanEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/loans", Handle)
               .WithName("CreateLoan")
               .WithTags("Loans")
               .RequirePermission("loans.create")
               .WithSummary("Crea un nuevo préstamo para un cliente usando una configuración de plazo.")
               .Produces<Guid>(StatusCodes.Status201Created)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromBody] CreateLoanRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            IValidator<CreateLoanCommand> validator,
            CancellationToken ct)
        {
            // 1. Resolver user_id desde los claims
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? claimsPrincipal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var createdByUserId))
            {
                return Results.Unauthorized();
            }

            // 2. Validar formato del CustomerId
            if (string.IsNullOrWhiteSpace(request.CustomerId))
                return Results.BadRequest(new { Message = "El campo 'customerId' es obligatorio y no puede estar vacío." });

            if (!Guid.TryParse(request.CustomerId, out var parsedCustomerId))
                return Results.BadRequest(new { Message = $"El valor '{request.CustomerId}' no es un identificador UUID válido para 'customerId'. Use el formato: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx." });

            // 3. Validar formato del LoanConfigId
            if (string.IsNullOrWhiteSpace(request.LoanConfigId))
                return Results.BadRequest(new { Message = "El campo 'loanConfigId' es obligatorio y no puede estar vacío." });

            if (!Guid.TryParse(request.LoanConfigId, out var parsedLoanConfigId))
                return Results.BadRequest(new { Message = $"El valor '{request.LoanConfigId}' no es un identificador UUID válido para 'loanConfigId'. Use el formato: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx." });

            // 4. Resolver collector_id desde los claims si es un cobrador autenticado
            Guid? createdByCollectorId = null;
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;

            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedCollectorId))
            {
                createdByCollectorId = parsedCollectorId;
            }

            bool isAdmin = claimsPrincipal.IsInRole("Admin") || claimsPrincipal.IsInRole("SuperAdmin");

            var command = new CreateLoanCommand(
                CustomerId: parsedCustomerId,
                CreatedByCollectorId: createdByCollectorId,
                CreatedByUserId: createdByUserId,
                Amount: request.Amount,
                LoanConfigId: parsedLoanConfigId,
                FirstPaymentDate: request.FirstPaymentDate,
                ExcludeSundays: request.ExcludeSundays,
                IsAdmin: isAdmin,
                AdjustmentPosition: request.AdjustmentPosition ?? "last"
            );

            // 3. Validar formatos usando FluentValidation
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            try
            {
                var loanId = await mediator.Send(command, ct);
                return Results.Created($"/api/v1/loans/{loanId}", new { Id = loanId });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { Message = ex.Message });
            }
        }

        private sealed record CreateLoanRequest(
            string? CustomerId,
            decimal Amount,
            string? LoanConfigId,
            DateOnly FirstPaymentDate,
            bool ExcludeSundays,
            string? AdjustmentPosition
        );
    }
}