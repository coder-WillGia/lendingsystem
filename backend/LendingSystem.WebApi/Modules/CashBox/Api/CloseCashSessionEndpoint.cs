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
    public sealed class CloseCashSessionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/cashbox/close", Handle)
               .WithName("CloseCashSession")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        public record CloseCashSessionRequest(Guid CollectorId, decimal DeclaredCash, string? Notes);

        private static async Task<IResult> Handle(
            CloseCashSessionRequest request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) del administrador." }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (request.CollectorId == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El ID del cobrador es requerido." });
            }

            // Buscar la sesión de caja activa del cobrador especificado
            var activeSession = await dbContext.CollectorCashSessions
                .FirstOrDefaultAsync(s => s.CollectorId == request.CollectorId && s.Status == CashSessionStatus.Open, ct);

            if (activeSession == null)
            {
                return Results.BadRequest(new { Message = "El cobrador especificado no tiene una caja abierta actualmente." });
            }

            var collectorId = request.CollectorId;

            // 1. Cobros Recaudados (Payments)
            var totalCollected = await dbContext.Payments
                .Where(p => p.CollectorId == collectorId && p.PaidAt >= activeSession.OpenedAt && !p.IsDeleted)
                .SumAsync(p => p.AmountPaid.Amount, ct);

            // 2. Desembolsos de Préstamos (Loans created by this collector)
            var totalLent = await dbContext.Loans
                .Where(l => l.CreatedByCollectorId == collectorId && l.StartDate >= activeSession.OpenedAt && !l.IsDeleted)
                .SumAsync(l => l.PrincipalAmount.Amount, ct);

            // 3. Gastos Aprobados (Expenses)
            var totalExpenses = await dbContext.Expenses
                .Where(e => e.CollectorId == collectorId && e.ExpenseDate >= activeSession.OpenedAt && e.Status == ExpenseStatus.Approved && !e.IsDeleted)
                .SumAsync(e => e.Amount.Amount, ct);

            // 4. Inflows manuales en la semana (CashMovements - Inflow) - Excluyendo cobros automáticos
            var totalInflows = await dbContext.CashMovements
                .Where(c => c.CollectorId == collectorId && c.Type == CashMovementType.Inflow && c.Timestamp >= activeSession.OpenedAt && !c.Description.StartsWith("Collection of installment") && !c.IsDeleted)
                .SumAsync(c => c.Amount.Amount, ct);

            // 5. Outflows manuales en la semana (CashMovements - Outflow)
            var totalOutflows = await dbContext.CashMovements
                .Where(c => c.CollectorId == collectorId && c.Type == CashMovementType.Outflow && c.Timestamp >= activeSession.OpenedAt && !c.IsDeleted)
                .SumAsync(c => c.Amount.Amount, ct);

            // Calcular saldo esperado
            var expectedCash = activeSession.StartingCash + totalCollected + totalInflows - totalLent - totalExpenses - totalOutflows;

            // Cerrar la sesión
            activeSession.Close(request.DeclaredCash, expectedCash, request.Notes);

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
