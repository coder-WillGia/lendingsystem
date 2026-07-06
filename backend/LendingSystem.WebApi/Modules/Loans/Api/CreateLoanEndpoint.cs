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

            // 2. Resolver collector_id desde los claims si es un cobrador autenticado
            Guid? createdByCollectorId = null;
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;

            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedCollectorId))
            {
                createdByCollectorId = parsedCollectorId;
            }

            bool isAdmin = claimsPrincipal.IsInRole("Admin") || claimsPrincipal.IsInRole("SuperAdmin");

            var command = new CreateLoanCommand(
                CustomerId: request.CustomerId,
                CreatedByCollectorId: createdByCollectorId,
                CreatedByUserId: createdByUserId,
                Amount: request.Amount,
                LoanConfigId: request.LoanConfigId,
                FirstPaymentDate: request.FirstPaymentDate,
                LastPaymentDate: request.LastPaymentDate,
                ExcludeSundays: request.ExcludeSundays,
                IsAdmin: isAdmin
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
            Guid CustomerId,
            decimal Amount,
            int LoanConfigId,
            DateOnly FirstPaymentDate,
            DateOnly LastPaymentDate,
            bool ExcludeSundays
        );
    }
}