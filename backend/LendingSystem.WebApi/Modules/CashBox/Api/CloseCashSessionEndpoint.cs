using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.Expenses.Domain.Entities;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CashBox.Api
{
    /// <summary>
    /// Endpoint para que el Administrador cierre la caja semanal de un cobrador y registre la conciliación de efectivo físico.
    /// </summary>
    public sealed class CloseCashSessionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/cashbox/close", Handle)
               .WithName("CloseCashSession")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Cierra la caja semanal de un cobrador y calcula la diferencia contra el dinero físico entregado. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <summary>
        /// Datos requeridos para cerrar la caja de un cobrador.
        /// </summary>
        /// <param name="CollectorId">ID del cobrador al que se le cerrará la caja.</param>
        /// <param name="DeclaredCash">Cantidad real de dinero físico que el cobrador entrega en la oficina.</param>
        /// <param name="Notes">Comentarios u observaciones adicionales sobre el arqueo o diferencias encontradas.</param>
        public record CloseCashSessionRequest(Guid? CollectorId, decimal? DeclaredCash, string? Notes);

        private static async Task<IResult> Handle(
            CloseCashSessionRequest? request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar cuerpo de la solicitud no nulo
            if (request == null)
            {
                return Results.BadRequest(new { Message = "La solicitud no puede estar vacía. Debe proporcionar un JSON válido en el cuerpo." });
            }

            // 2. Validar que el ID del cobrador no sea nulo ni vacío
            if (!request.CollectorId.HasValue || request.CollectorId == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El campo 'collectorId' es obligatorio. Debe especificar el identificador de cobrador (GUID)." });
            }

            // 3. Validar que el dinero físico declarado no sea nulo ni negativo
            if (!request.DeclaredCash.HasValue)
            {
                return Results.BadRequest(new { Message = "El campo 'declaredCash' es obligatorio. Debe especificar la cantidad de dinero físico entregada por el cobrador." });
            }

            if (request.DeclaredCash.Value < 0)
            {
                return Results.BadRequest(new { Message = "El dinero físico declarado ('declaredCash') no puede ser un valor negativo. Ingrese una cantidad válida igual o mayor a cero." });
            }

            // 4. Extraer tenant_id del administrador
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 5. Buscar la sesión de caja activa del cobrador
            var activeSession = await dbContext.CollectorCashSessions
                .FirstOrDefaultAsync(s => s.CollectorId == request.CollectorId.Value && s.Status == CashSessionStatus.Open, ct);

            if (activeSession == null)
            {
                return Results.BadRequest(new { Message = $"El cobrador con ID '{request.CollectorId.Value}' no tiene ninguna caja abierta actualmente para poder realizar el cierre." });
            }

            var collectorId = request.CollectorId.Value;

            // 6. Consultar y sumar los movimientos del periodo de la caja
            // A. Cobros Recaudados (Payments)
            var totalCollected = await dbContext.Payments
                .Where(p => p.CollectorId == collectorId && p.PaidAt >= activeSession.OpenedAt && !p.IsDeleted)
                .SumAsync(p => p.AmountPaid.Amount, ct);

            // B. Desembolsos de Préstamos (Loans created by this collector)
            var totalLent = await dbContext.Loans
                .Where(l => l.CreatedByCollectorId == collectorId && l.StartDate >= activeSession.OpenedAt && !l.IsDeleted)
                .SumAsync(l => l.PrincipalAmount.Amount, ct);

            // C. Gastos Aprobados (Expenses)
            var totalExpenses = await dbContext.Expenses
                .Where(e => e.CollectorId == collectorId && e.ExpenseDate >= activeSession.OpenedAt && e.Status == ExpenseStatus.Approved && !e.IsDeleted)
                .SumAsync(e => e.Amount.Amount, ct);

            // D. Inflows manuales en la semana (CashMovements - Inflow) - Excluyendo cobros automáticos
            var totalInflows = await dbContext.CashMovements
                .Where(c => c.CollectorId == collectorId && c.Type == CashMovementType.Inflow && c.Timestamp >= activeSession.OpenedAt && !c.Description.StartsWith("Collection of installment") && !c.IsDeleted)
                .SumAsync(c => c.Amount.Amount, ct);

            // E. Outflows manuales en la semana (CashMovements - Outflow)
            var totalOutflows = await dbContext.CashMovements
                .Where(c => c.CollectorId == collectorId && c.Type == CashMovementType.Outflow && c.Timestamp >= activeSession.OpenedAt && !c.IsDeleted)
                .SumAsync(c => c.Amount.Amount, ct);

            // Calcular saldo esperado
            var expectedCash = activeSession.StartingCash + totalCollected + totalInflows - totalLent - totalExpenses - totalOutflows;

            // 7. Cerrar la sesión aplicando la lógica de negocio y guardar cambios
            activeSession.Close(request.DeclaredCash.Value, expectedCash, request.Notes);

            dbContext.CollectorCashSessions.Update(activeSession);
            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                Message = "Caja cerrada correctamente.",
                SessionId = activeSession.Id,
                CollectorId = activeSession.CollectorId,
                ClosedAt = activeSession.ClosedAt,
                StartingCash = activeSession.StartingCash,
                ExpectedCash = expectedCash,
                DeclaredCash = activeSession.DeclaredCash,
                Difference = activeSession.Difference,
                Notes = activeSession.Notes
            });
        }
    }
}
