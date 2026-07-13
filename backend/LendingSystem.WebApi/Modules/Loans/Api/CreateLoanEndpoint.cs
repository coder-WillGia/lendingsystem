using System;
using System.ComponentModel;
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
                AdjustmentPosition: request.AdjustmentPosition ?? "last",
                ForceDuplicate: request.ForceDuplicate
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
                if (ex.Message.StartsWith("WARNING_DUPLICATE:"))
                {
                    var msg = ex.Message.Substring("WARNING_DUPLICATE:".Length);
                    return Results.Json(new { IsWarning = true, Message = msg }, statusCode: StatusCodes.Status409Conflict);
                }
                return Results.BadRequest(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Payload para crear y registrar un préstamo real en la base de datos.
        /// Se recomienda usar primero POST /api/v1/loans/simulate para validar el cronograma
        /// antes de llamar a este endpoint con los mismos datos.
        /// </summary>
        private sealed record CreateLoanRequest(
            /// <summary>
            /// UUID del cliente al que se le otorgará el préstamo. Obligatorio.
            /// Consultar IDs disponibles en GET /api/v1/tenant/customers.
            /// Formato: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
            /// </summary>
            [Description("UUID del cliente a quien se otorga el préstamo. Ver GET /api/v1/tenant/customers.")]
            string? CustomerId,

            /// <summary>
            /// Monto de capital a prestar en soles. Obligatorio. Debe ser mayor a 0.
            /// Ejemplo: 1000.00
            /// </summary>
            [Description("Monto de capital a prestar en soles. Debe ser mayor a 0. Ej: 1000.00")]
            decimal Amount,

            /// <summary>
            /// UUID de la configuración de plazo e interés a aplicar.
            /// Obligatorio. Consultar IDs disponibles en GET /api/v1/loan-configurations.
            /// Formato: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
            /// </summary>
            [Description("UUID de la configuración de plazo e interés. Ver GET /api/v1/loan-configurations.")]
            string? LoanConfigId,

            /// <summary>
            /// Fecha del primer cobro de cuota. Obligatorio. Formato: YYYY-MM-DD.
            /// Regla Admin: puede ser hasta 7 días en el pasado.
            /// Regla Cobrador: no puede ser una fecha pasada.
            /// Ejemplo: 2026-07-10
            /// </summary>
            [Description("Fecha del primer pago. Formato: YYYY-MM-DD. Admin: hasta 7 días atrás. Cobrador: no puede ser en el pasado.")]
            DateOnly FirstPaymentDate,

            /// <summary>
            /// Indica si los domingos deben omitirse del cronograma de pagos.
            /// true  = no se generan cuotas en domingo.
            /// false = se cobran todos los días incluyendo domingo.
            /// </summary>
            [Description("true = omitir domingos del cronograma. false = cobrar todos los días.")]
            bool ExcludeSundays,

            /// <summary>
            /// [Opcional] Posición de la cuota con monto diferente (residuo de la división entera del total entre N cuotas).
            /// "last"  (por defecto): todas las cuotas base son iguales y la última absorbe el residuo.
            /// "first": la primera cuota absorbe el residuo y todas las siguientes son iguales.
            /// Si no se envía, aplica "last" automáticamente.
            /// </summary>
            [Description("[Opcional] Posición de la cuota ajustada. Valores: 'first' | 'last'. Por defecto: 'last'.")]
            string? AdjustmentPosition,
 
            /// <summary>
            /// [Opcional] Indica si debe omitirse la advertencia de préstamo duplicado para el mismo día.
            /// </summary>
            [Description("[Opcional] Forzar la creación si se detecta un préstamo hoy con el mismo monto.")]
            bool ForceDuplicate = false
        );
    }
}