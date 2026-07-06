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
            // 1. Resolver collector_id desde los claims si es un cobrador autenticado
            Guid createdByCollectorId;
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;

            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedCollectorId))
            {
                createdByCollectorId = parsedCollectorId;
            }
            else
            {
                // Si es un administrador, debe especificar a qué cobrador se le asigna en el body
                if (request.CreatedByCollectorId == null || request.CreatedByCollectorId == Guid.Empty)
                {
                    return Results.BadRequest(new { Message = "El ID del cobrador (CreatedByCollectorId) es obligatorio para administradores." });
                }
                createdByCollectorId = request.CreatedByCollectorId.Value;
            }

            var command = new CreateLoanCommand(
                CustomerId: request.CustomerId,
                CreatedByCollectorId: createdByCollectorId,
                Amount: request.Amount,
                LoanConfigId: request.LoanConfigId,
                FirstPaymentDate: request.FirstPaymentDate,
                LastPaymentDate: request.LastPaymentDate,
                ExcludeSundays: request.ExcludeSundays
            );

            // 2. Validar formatos usando FluentValidation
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
            Guid CustomerId,
            Guid? CreatedByCollectorId,
            decimal Amount,
            int LoanConfigId,
            DateOnly FirstPaymentDate,
            DateOnly LastPaymentDate,
            bool ExcludeSundays
        );
    }
}