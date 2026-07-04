using System;
using LendingSystem.Core.Modules.Loans.Application.CreateLoan;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public class CreateLoanEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/loans", async ([FromBody] CreateLoanCommand command, IMediator mediator) =>
            {
                try
                {
                    var loanId = await mediator.Send(command);
                    return Results.Created($"/api/v1/loans/{loanId}", new { Id = loanId });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { Message = ex.Message });
                }
            })
            .WithName("CreateLoan")
            .WithTags("Loans")
            .WithSummary("Crea un nuevo préstamo y genera su cronograma de pagos.");
        }
    }
}