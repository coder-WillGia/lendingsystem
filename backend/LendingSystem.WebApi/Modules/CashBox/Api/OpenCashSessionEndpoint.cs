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
    /// <summary>
    /// Endpoint para que el Administrador aperture la caja semanal de un cobrador específico.
    /// </summary>
    public sealed class OpenCashSessionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/tenant/cashbox/open", Handle)
               .WithName("OpenCashSession")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Apertura la caja semanal de un cobrador con un monto inicial. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <summary>
        /// Datos requeridos para aperturar la caja del cobrador.
        /// </summary>
        /// <param name="CollectorId">ID del cobrador al que se le abrirá la caja.</param>
        /// <param name="StartingCash">Monto de apertura. Opcional: si se omite, se usa el configurado en cash_box_settings.</param>
        public record OpenCashSessionRequest(Guid? CollectorId, decimal? StartingCash);

        private static async Task<IResult> Handle(
            OpenCashSessionRequest? request,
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
                return Results.BadRequest(new { Message = "El campo 'collectorId' es obligatorio. Debe especificar un identificador de cobrador válido (GUID)." });
            }

            // 3. Extraer e identificar tenant_id del administrador
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." }, statusCode: StatusCodes.Status403Forbidden);
            }

            // 4. Validar que el cobrador exista y pertenezca al tenant del administrador
            var collectorExists = await dbContext.Collectors
                .AnyAsync(c => c.Id == request.CollectorId.Value && c.TenantId == tenantId && !c.IsDeleted, ct);

            if (!collectorExists)
            {
                return Results.BadRequest(new { Message = $"El cobrador con ID '{request.CollectorId.Value}' no existe en el sistema o no pertenece a su empresa." });
            }

            // 5. Validar que no haya una caja abierta para este cobrador
            var activeSession = await dbContext.CollectorCashSessions
                .FirstOrDefaultAsync(s => s.CollectorId == request.CollectorId.Value && s.Status == CashSessionStatus.Open, ct);

            if (activeSession != null)
            {
                return Results.BadRequest(new {
                    Message = $"El cobrador ya tiene una caja abierta que se inició el {activeSession.OpenedAt:dd/MM/yyyy HH:mm}. Debe cerrar esa caja antes de abrir una nueva."
                });
            }

            // 6. Determinar monto de apertura:
            //    - Si el admin envió un valor válido (>= 0) en el body, se usa ese (override manual).
            //    - Si no, se lee de cash_box_settings; y si tampoco existe, se usa el default de 500.
            decimal startingCash;

            if (request.StartingCash.HasValue && request.StartingCash.Value >= 0)
            {
                // Override manual del administrador
                startingCash = request.StartingCash.Value;
            }
            else
            {
                var cashSettings = await dbContext.CashBoxSettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.TenantId == tenantId, ct);
                startingCash = cashSettings?.DefaultOpeningAmount ?? 500m;
            }

            // 7. Crear y guardar la nueva sesión de caja
            var newSession = new CollectorCashSession(tenantId, request.CollectorId.Value, startingCash);
            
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
