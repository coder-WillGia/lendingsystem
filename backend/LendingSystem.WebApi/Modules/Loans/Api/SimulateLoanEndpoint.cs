using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using LendingSystem.Core.Modules.Loans.Application.SimulateLoan;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public class SimulateLoanEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/loans/simulate", Handle)
               .WithName("SimulateLoan")
               .WithTags("Loans")
               .RequirePermission("loans.create")
               .WithSummary("Previsualiza/Simula el cronograma y montos del préstamo en memoria.")
               .Produces<SimulateLoanResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromBody] SimulateLoanRequest request,
            IMediator mediator,
            IValidator<SimulateLoanQuery> validator,
            CancellationToken ct)
        {
            // 1. Validar formato del LoanConfigId antes de construir la query
            if (string.IsNullOrWhiteSpace(request.LoanConfigId))
                return Results.BadRequest(new { Message = "El campo 'loanConfigId' es obligatorio y no puede estar vacío." });

            if (!Guid.TryParse(request.LoanConfigId, out var parsedLoanConfigId))
                return Results.BadRequest(new { Message = $"El valor '{request.LoanConfigId}' no es un identificador UUID válido para 'loanConfigId'. Asegúrese de enviar un UUID con el formato correcto: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx." });

            // 2. Construir la query con los datos ya validados
            var query = new SimulateLoanQuery(
                Amount: request.Amount,
                LoanConfigId: parsedLoanConfigId,
                FirstPaymentDate: request.FirstPaymentDate,
                ExcludeSundays: request.ExcludeSundays,
                Page: request.Page ?? 1,
                PageSize: request.PageSize ?? 10,
                AdjustmentPosition: request.AdjustmentPosition ?? "last"
            );

            // 3. Validar el resto de campos con FluentValidation
            var validationResult = await validator.ValidateAsync(query, ct);
            if (!validationResult.IsValid)
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });

            try
            {
                var result = await mediator.Send(query, ct);
                return Results.Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { Message = ex.Message });
            }
        }

        private sealed record SimulateLoanRequest(
            decimal Amount,
            string? LoanConfigId,
            DateOnly FirstPaymentDate,
            bool ExcludeSundays,
            int? Page,
            int? PageSize,
            string? AdjustmentPosition
        );
    }
}
