using System;
using System.ComponentModel;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using LendingSystem.Core.Modules.Payments.Application.GetPaymentsHistory;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Payments.Api
{
    /// <summary>
    /// Endpoint administrativo para buscar e inspeccionar el historial detallado de pagos de cuotas de forma paginada.
    /// Exclusivo para administradores.
    /// </summary>
    public class GetPaymentsHistoryEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/payments/search", Handle)
               .WithName("GetPaymentsHistory")
               .WithTags("Payments")
               .RequirePermission("payments.read")
               .WithSummary("Busca e inspecciona los pagos de cuotas con filtros por préstamo, cliente y paginación en el payload JSON. Exclusivo para Administradores.")
               .Produces<PagedResult<PaymentDetailDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromBody] SearchPaymentsRequest request,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            IValidator<GetPaymentsHistoryQuery> validator,
            CancellationToken ct)
        {
            // 1. Restricción explícita de rol administrativo
            bool isAdmin = claimsPrincipal.IsInRole("Admin") || claimsPrincipal.IsInRole("SuperAdmin");
            if (!isAdmin)
            {
                return Results.Forbid();
            }

            // 2. Resolver tenant_id
            var tenantIdClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            // 3. Validar formato de LoanId si se provee
            Guid? parsedLoanId = null;
            if (!string.IsNullOrWhiteSpace(request.LoanId))
            {
                if (!Guid.TryParse(request.LoanId, out var loanGuid))
                {
                    return Results.BadRequest(new { Message = $"El valor '{request.LoanId}' no es un identificador UUID válido para 'loanId'. Asegúrese de enviar un UUID en formato correcto." });
                }
                parsedLoanId = loanGuid;
            }

            // 4. Validar formato de CustomerId si se provee
            Guid? parsedCustomerId = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerId))
            {
                if (!Guid.TryParse(request.CustomerId, out var customerGuid))
                {
                    return Results.BadRequest(new { Message = $"El valor '{request.CustomerId}' no es un identificador UUID válido para 'customerId'. Asegúrese de enviar un UUID en formato correcto." });
                }
                parsedCustomerId = customerGuid;
            }

            // 5. Construir la consulta
            var query = new GetPaymentsHistoryQuery(
                TenantId: tenantId,
                LoanId: parsedLoanId,
                CustomerId: parsedCustomerId,
                Page: request.Page ?? 1,
                PageSize: request.PageSize ?? 10
            );

            // 6. Validar con FluentValidation
            var validationResult = await validator.ValidateAsync(query, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            var result = await mediator.Send(query, ct);
            return Results.Ok(result);
        }

        /// <summary>
        /// Representa el payload JSON de búsqueda para consultar el historial detallado de pagos.
        /// </summary>
        private sealed record SearchPaymentsRequest(
            /// <summary>
            /// [Opcional] UUID del préstamo específico que se desea filtrar.
            /// Formato esperado: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
            /// </summary>
            [Description("[Opcional] UUID del préstamo a filtrar.")]
            string? LoanId,

            /// <summary>
            /// [Opcional] UUID del cliente específico del cual se quieren ver sus pagos.
            /// Formato esperado: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
            /// </summary>
            [Description("[Opcional] UUID del cliente a filtrar.")]
            string? CustomerId,

            /// <summary>
            /// [Opcional] Número de página para la consulta. Por defecto: 1.
            /// </summary>
            [Description("[Opcional] Número de página. Por defecto: 1.")]
            int? Page,

            /// <summary>
            /// [Opcional] Cantidad de registros por página. Rango permitido: 1 a 100. Por defecto: 10.
            /// </summary>
            [Description("[Opcional] Tamaño de página. Rango: 1-100. Por defecto: 10.")]
            int? PageSize
        );
    }
}


