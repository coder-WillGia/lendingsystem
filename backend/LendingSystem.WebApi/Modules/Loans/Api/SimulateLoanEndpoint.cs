using System;
using System.ComponentModel;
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

        /// <summary>
        /// Payload para simular el cronograma de cuotas en memoria, sin persistir datos.
        /// Los campos <c>Page</c>, <c>PageSize</c> y <c>AdjustmentPosition</c> son opcionales y tienen valores por defecto.
        /// </summary>
        private sealed record SimulateLoanRequest(
            /// <summary>
            /// Monto de capital a prestar en soles. Obligatorio. Debe ser mayor a 0.
            /// Ejemplo: 1000.00
            /// </summary>
            [Description("Monto de capital a prestar en soles. Debe ser mayor a 0. Ej: 1000.00")]
            decimal Amount,

            /// <summary>
            /// UUID de la configuración de plazo e interés a aplicar al préstamo.
            /// Obligatorio. Obtener los IDs disponibles desde GET /api/v1/loan-configurations.
            /// Formato esperado: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
            /// </summary>
            [Description("UUID de la configuración de plazo e interés. Ver GET /api/v1/loan-configurations.")]
            string? LoanConfigId,

            /// <summary>
            /// Fecha del primer cobro de cuota. Obligatorio.
            /// Formato: YYYY-MM-DD. Ejemplo: 2026-07-10
            /// </summary>
            [Description("Fecha del primer pago. Formato: YYYY-MM-DD. Ej: 2026-07-10")]
            DateOnly FirstPaymentDate,

            /// <summary>
            /// Indica si los domingos deben omitirse del cronograma de pagos.
            /// true  = no se generan cuotas en domingo.
            /// false = se cobran todos los días incluyendo domingo.
            /// </summary>
            [Description("true = omitir domingos del cronograma. false = cobrar todos los días.")]
            bool ExcludeSundays,

            /// <summary>
            /// [Opcional] Número de página para paginar el listado de cuotas del cronograma.
            /// Por defecto: 1. Debe ser mayor a 0.
            /// </summary>
            [Description("[Opcional] Número de página de cuotas. Por defecto: 1.")]
            int? Page,

            /// <summary>
            /// [Opcional] Cantidad de cuotas que se muestran por página.
            /// Rango permitido: 1 a 100. Por defecto: 10.
            /// </summary>
            [Description("[Opcional] Cuotas por página. Rango: 1-100. Por defecto: 10.")]
            int? PageSize,

            /// <summary>
            /// [Opcional] Posición de la cuota con monto diferente (residuo de la división entera del total entre N cuotas).
            /// "last"  (por defecto): todas las cuotas base son iguales y la última absorbe el residuo.
            /// "first": la primera cuota absorbe el residuo y todas las siguientes son iguales.
            /// Si no se envía el campo, aplica "last" automáticamente.
            /// </summary>
            [Description("[Opcional] Posición de la cuota ajustada. Valores: 'first' | 'last'. Por defecto: 'last'.")]
            string? AdjustmentPosition
        );
    }
}
