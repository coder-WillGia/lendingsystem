using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.Expenses.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CashBox.Api
{
    /// <summary>
    /// Endpoint para listar el resumen del estado de caja de todos los cobradores de forma paginada.
    /// </summary>
    public sealed class GetCollectorsCashSummaryEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/cashbox/summary", Handle)
               .WithName("GetCollectorsCashSummary")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Lista el estado de caja y saldo de todos los cobradores de forma paginada. Exclusivo para Administradores.")
               .Produces<PagedResult<CollectorCashSummaryItem>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <summary>
        /// Representa un item de resumen de caja de un cobrador.
        /// </summary>
        public record CollectorCashSummaryItem(
            Guid CollectorId,
            string CollectorName,
            string PhoneNumber,
            string Status,
            DateTime? OpenedAt,
            decimal StartingCash,
            decimal ExpectedCash,
            bool IsNegative
        );

        private static async Task<IResult> Handle(
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar que la paginación no tenga valores negativos o cero si se proveen
            if (page.HasValue && page.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El número de página ('page') debe ser un entero mayor o igual a 1." });
            }

            if (pageSize.HasValue && pageSize.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El tamaño de página ('pageSize') debe ser un entero mayor o igual a 1." });
            }

            // 2. Extraer e identificar tenant_id del administrador
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." }, statusCode: StatusCodes.Status403Forbidden);
            }

            int pageNumber = page ?? 1;
            int size = pageSize ?? 10;

            // 3. Obtener la cantidad total de cobradores (no eliminados y no cajas de oficina)
            var totalCount = await dbContext.Collectors
                .Where(c => c.TenantId == tenantId && !c.IsDeleted && !c.IsOfficeBox)
                .CountAsync(ct);

            // 4. Traer los cobradores paginados ordenados por nombre completo de usuario
            var collectors = await dbContext.Collectors
                .Include(c => c.User)
                .Where(c => c.TenantId == tenantId && !c.IsDeleted && !c.IsOfficeBox)
                .OrderBy(c => c.User != null ? c.User.FullName : string.Empty)
                .Skip((pageNumber - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            // 5. Obtener todas las sesiones de caja abiertas del tenant para optimizar consultas en memoria
            var openSessions = await dbContext.CollectorCashSessions
                .Where(s => s.TenantId == tenantId && s.Status == CashSessionStatus.Open)
                .ToListAsync(ct);

            var itemsList = new System.Collections.Generic.List<CollectorCashSummaryItem>();

            foreach (var collector in collectors)
            {
                var activeSession = openSessions.FirstOrDefault(s => s.CollectorId == collector.Id);

                if (activeSession == null)
                {
                    itemsList.Add(new CollectorCashSummaryItem(
                        collector.Id,
                        collector.User?.FullName ?? "Cobrador sin Nombre",
                        collector.PhoneNumber,
                        "Closed",
                        null,
                        0.00m,
                        0.00m,
                        false
                    ));
                    continue;
                }

                // A. Cobros Recaudados (Payments)
                var totalCollected = await dbContext.Payments
                    .Where(p => p.CollectorId == collector.Id && p.PaidAt >= activeSession.OpenedAt && !p.IsDeleted)
                    .SumAsync(p => p.AmountPaid.Amount, ct);

                // B. Desembolsos de Préstamos (Loans)
                var totalLent = await dbContext.Loans
                    .Where(l => l.CreatedByCollectorId == collector.Id && l.StartDate >= activeSession.OpenedAt && !l.IsDeleted)
                    .SumAsync(l => l.PrincipalAmount.Amount, ct);

                // C. Gastos Aprobados (Expenses)
                var totalExpenses = await dbContext.Expenses
                    .Where(e => e.CollectorId == collector.Id && e.ExpenseDate >= activeSession.OpenedAt && e.Status == ExpenseStatus.Approved && !e.IsDeleted)
                    .SumAsync(e => e.Amount.Amount, ct);

                // D. Inflows manuales en la semana (CashMovements - Inflow) - Excluyendo cobros automáticos
                var totalInflows = await dbContext.CashMovements
                    .Where(c => c.CollectorId == collector.Id && c.Type == CashMovementType.Inflow && c.Timestamp >= activeSession.OpenedAt && !c.Description.StartsWith("Collection of installment") && !c.IsDeleted)
                    .SumAsync(c => c.Amount.Amount, ct);

                // E. Outflows manuales en la semana (CashMovements - Outflow)
                var totalOutflows = await dbContext.CashMovements
                    .Where(c => c.CollectorId == collector.Id && c.Type == CashMovementType.Outflow && c.Timestamp >= activeSession.OpenedAt && !c.IsDeleted)
                    .SumAsync(c => c.Amount.Amount, ct);

                // Calcular saldo esperado
                var expectedCash = activeSession.StartingCash + totalCollected + totalInflows - totalLent - totalExpenses - totalOutflows;

                itemsList.Add(new CollectorCashSummaryItem(
                    collector.Id,
                    collector.User?.FullName ?? "Cobrador sin Nombre",
                    collector.PhoneNumber,
                    "Open",
                    activeSession.OpenedAt,
                    activeSession.StartingCash,
                    expectedCash,
                    expectedCash < 0
                ));
            }

            var pagedResult = PagedResult<CollectorCashSummaryItem>.Create(itemsList, totalCount, pageNumber, size);
            return Results.Ok(pagedResult);
        }
    }
}
