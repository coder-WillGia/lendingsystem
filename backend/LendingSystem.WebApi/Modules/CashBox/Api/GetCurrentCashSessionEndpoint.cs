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
    /// Endpoint para consultar el estado actual del saldo y balance de caja en tiempo real.
    /// Soporta consulta del propio cobrador (Móvil) y de cualquier cobrador (Administrador).
    /// </summary>
    public sealed class GetCurrentCashSessionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            // Ruta para el Cobrador (Lectura de su propia caja via token)
            app.MapGet("/api/v1/tenant/cashbox/current", HandleSelf)
               .WithName("GetCurrentCashSessionSelf")
               .WithTags("CashBox")
               .RequirePermission("cash_movements.read")
               .WithSummary("Consulta el estado y balance actual de la caja del cobrador autenticado. Exclusivo para Cobradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);

            // Ruta para el Administrador (Consulta cualquier caja via ID)
            app.MapGet("/api/v1/tenant/cashbox/{collectorId:guid}/current", HandleForCollector)
               .WithName("GetCurrentCashSessionForCollector")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Consulta el estado y balance actual de la caja de cualquier cobrador mediante su ID. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> HandleSelf(
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión actual." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var collectorClaim = claimsPrincipal.FindFirst("collector_id")?.Value;
            if (string.IsNullOrEmpty(collectorClaim) || !Guid.TryParse(collectorClaim, out var collectorId))
            {
                return Results.Json(new { Message = "No se pudo identificar el cobrador asociado a su cuenta. Inicie sesión nuevamente en la APK." }, statusCode: StatusCodes.Status403Forbidden);
            }

            return await GetCashSessionDetailsAsync(tenantId, collectorId, dbContext, ct);
        }

        private static async Task<IResult> HandleForCollector(
            Guid collectorId,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (collectorId == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El identificador del cobrador ('collectorId') en la URL es requerido y no puede ser un GUID vacío." });
            }

            // Validar que el cobrador exista y pertenezca al tenant del administrador
            var collectorExists = await dbContext.Collectors
                .AnyAsync(c => c.Id == collectorId && c.TenantId == tenantId && !c.IsDeleted, ct);

            if (!collectorExists)
            {
                return Results.BadRequest(new { Message = $"El cobrador con ID '{collectorId}' no existe o no pertenece a su empresa." });
            }

            return await GetCashSessionDetailsAsync(tenantId, collectorId, dbContext, ct);
        }

        private static async Task<IResult> GetCashSessionDetailsAsync(
            Guid tenantId,
            Guid collectorId,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // Buscar la sesión de caja activa
            var activeSession = await dbContext.CollectorCashSessions
                .FirstOrDefaultAsync(s => s.CollectorId == collectorId && s.Status == CashSessionStatus.Open, ct);

            if (activeSession == null)
            {
                return Results.Ok(new
                {
                    Status = "Closed",
                    Message = "No hay ninguna caja abierta actualmente para este cobrador."
                });
            }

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

            return Results.Ok(new
            {
                Status = "Open",
                SessionId = activeSession.Id,
                CollectorId = activeSession.CollectorId,
                OpenedAt = activeSession.OpenedAt,
                StartingCash = activeSession.StartingCash,
                TotalCollected = totalCollected,
                TotalLent = totalLent,
                TotalExpenses = totalExpenses,
                TotalInflows = totalInflows,
                TotalOutflows = totalOutflows,
                ExpectedCash = expectedCash
            });
        }
    }
}
