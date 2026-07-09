using System;
using System.Threading;
using System.Threading.Tasks;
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
               .WithSummary("Previsualiza/Simula el cronograma y montos del préstamo en memoria.")
               .Produces<SimulateLoanResult>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized);
        }

        private static async Task<IResult> Handle(
            [FromBody] SimulateLoanRequest request,
            IMediator mediator,
            CancellationToken ct)
        {
            if (request.Amount <= 0)
            {
                return Results.BadRequest(new { Message = "El monto del préstamo debe ser mayor a cero." });
            }

            var query = new SimulateLoanQuery(
                Amount: request.Amount,
                LoanConfigId: request.LoanConfigId,
                FirstPaymentDate: request.FirstPaymentDate,
                ExcludeSundays: request.ExcludeSundays
            );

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
            Guid LoanConfigId,
            DateOnly FirstPaymentDate,
            bool ExcludeSundays
        );
    }
}
