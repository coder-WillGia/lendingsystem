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
               .WithSummary("Registra un pago y amortiza las cuotas correspondientes.");
        }

        private static async Task<IResult> Handle(
            [FromBody] ProcessPaymentRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            // 1. Resolver collector_id desde los claims si es un cobrador autenticado
            Guid collectorId;
            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;

            if (!string.IsNullOrEmpty(collectorClaim) && Guid.TryParse(collectorClaim, out var parsedCollectorId))
            {
                collectorId = parsedCollectorId;
            }
            else
            {
                // Si es un administrador, debe especificar qué cobrador recibe el dinero en el body
                if (request.CollectorId == null || request.CollectorId == Guid.Empty)
                {
                    return Results.BadRequest(new { Message = "El ID del cobrador (CollectorId) es obligatorio para administradores." });
                }
                collectorId = request.CollectorId.Value;
            }

            var command = new ProcessPaymentCommand(
                LoanId: request.LoanId,
                CollectorId: collectorId,
                Amount: request.Amount,
                Latitude: request.Latitude,
                Longitude: request.Longitude,
                CollectionAddress: request.CollectionAddress,
                Notes: request.Notes
            );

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
            Guid? CollectorId,
            decimal Amount,
            double Latitude,
            double Longitude,
            string? CollectionAddress,
            string? Notes
        );
    }
}