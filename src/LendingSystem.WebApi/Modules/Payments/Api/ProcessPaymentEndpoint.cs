using System;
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
            app.MapPost("/api/v1/payments", async ([FromBody] ProcessPaymentCommand command, IMediator mediator) =>
            {
                try
                {
                    await mediator.Send(command);
                    return Results.Ok(new { Message = "Pago procesado y cuotas amortizadas con éxito." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { Message = ex.Message });
                }
            })
            .WithName("ProcessPayment")
            .WithTags("Payments")
            .WithSummary("Registra un pago y amortiza las cuotas correspondientes.");
        }
    }
}