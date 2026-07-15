using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CashBox.Api
{
    public sealed class OpenCashSessionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/cashbox/open", Handle)
               .WithName("OpenCashSession")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        public record OpenCashSessionRequest(Guid CollectorId, decimal StartingCash);

        private static async Task<IResult> Handle(
            OpenCashSessionRequest request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión actual." }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (request.CollectorId == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El ID del cobrador es requerido." });
            }

            if (request.StartingCash < 0)
            {
                return Results.BadRequest(new { Message = "El monto inicial de caja no puede ser negativo." });
            }

            // Validar que el cobrador exista en este tenant y no esté eliminado
            var collectorExists = await dbContext.Collectors
                .AnyAsync(c => c.Id == request.CollectorId && c.TenantId == tenantId && !c.IsDeleted, ct);

            if (!collectorExists)
            {
                return Results.BadRequest(new { Message = "El cobrador especificado no existe o no pertenece a tu empresa." });
            }

            // Validar que no haya una caja abierta para este cobrador
            var activeSession = await dbContext.CollectorCashSessions
                .FirstOrDefaultAsync(s => s.CollectorId == request.CollectorId && s.Status == CashSessionStatus.Open, ct);

            if (activeSession != null)
            {
                return Results.BadRequest(new { Message = "Este cobrador ya tiene una caja abierta. Debe cerrarse antes de abrir una nueva." });
            }

            // Crear la nueva sesión
            var newSession = new CollectorCashSession(tenantId, request.CollectorId, request.StartingCash);
            
            dbContext.CollectorCashSessions.Add(newSession);
            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                Message = "Caja abierta correctamente para el cobrador.",
                SessionId = newSession.Id,
                CollectorId = newSession.CollectorId,
                OpenedAt = newSession.OpenedAt,
                StartingCash = newSession.StartingCash
            });
        }
    }
}
