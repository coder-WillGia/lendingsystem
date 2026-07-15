using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CashBox.Api
{
    /// <summary>
    /// Endpoint para que el Administrador registre una salida manual de dinero (Outflow) de la caja de un cobrador.
    /// </summary>
    public sealed class CreateCashOutflowEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/cashbox/outflow", Handle)
               .WithName("CreateCashOutflow")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Registra un egreso/salida manual de dinero de la caja activa de un cobrador. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <summary>
        /// Cuerpo de la solicitud para el egreso manual de dinero.
        /// </summary>
        /// <param name="CollectorId">ID del cobrador.</param>
        /// <param name="Amount">Monto a retirar/egresar (debe ser mayor a 0).</param>
        /// <param name="Description">Motivo o descripción de la salida (máximo 200 caracteres).</param>
        public record CreateCashOutflowRequest(Guid? CollectorId, decimal? Amount, string? Description);

        private static async Task<IResult> Handle(
            [FromBody] CreateCashOutflowRequest? request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar cuerpo de la solicitud no nulo
            if (request == null)
            {
                return Results.BadRequest(new { Message = "La solicitud no puede estar vacía." });
            }

            // 2. Validar campos obligatorios
            if (!request.CollectorId.HasValue || request.CollectorId == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El campo 'collectorId' es obligatorio." });
            }

            if (!request.Amount.HasValue || request.Amount.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El campo 'amount' es obligatorio y debe ser mayor que cero." });
            }

            if (string.IsNullOrWhiteSpace(request.Description))
            {
                return Results.BadRequest(new { Message = "El campo 'description' es obligatorio." });
            }

            if (request.Description.Length > 200)
            {
                return Results.BadRequest(new { Message = "La descripción no puede superar los 200 caracteres." });
            }

            // 3. Extraer tenant_id y user_id del administrador
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var userClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                         ?? claimsPrincipal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userClaim) || !Guid.TryParse(userClaim, out var adminUserId))
            {
                return Results.Unauthorized();
            }

            // 4. Validar que el cobrador exista y pertenezca al tenant
            var collectorExists = await dbContext.Collectors
                .AnyAsync(c => c.Id == request.CollectorId.Value && c.TenantId == tenantId && !c.IsDeleted, ct);

            if (!collectorExists)
            {
                return Results.BadRequest(new { Message = "El cobrador especificado no existe o no pertenece a su empresa." });
            }

            // 5. Validar que el cobrador tenga una caja abierta activa
            var activeSessionExists = await dbContext.CollectorCashSessions
                .AnyAsync(s => s.CollectorId == request.CollectorId.Value && s.Status == CashSessionStatus.Open, ct);

            if (!activeSessionExists)
            {
                return Results.BadRequest(new { Message = "El cobrador no tiene una sesión de caja activa abierta en este momento. Debe abrir la caja antes de registrar movimientos." });
            }

            // 6. Registrar la salida manual (Outflow)
            var movement = new CashMovement(
                tenantId,
                request.CollectorId.Value,
                CashMovementType.Outflow,
                request.Amount.Value,
                request.Description,
                adminUserId
            );

            dbContext.CashMovements.Add(movement);
            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                Message = "Egreso manual registrado correctamente en la caja del cobrador.",
                MovementId = movement.Id,
                CollectorId = movement.CollectorId,
                Type = movement.Type.ToString(),
                Amount = movement.Amount.Amount,
                Description = movement.Description,
                Timestamp = movement.Timestamp,
                AuthorizedById = movement.AuthorizedById
            });
        }
    }
}
