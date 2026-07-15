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
    /// Crea o actualiza (upsert) el monto de apertura predeterminado de caja del tenant.
    /// Si no existía configuración la crea; si ya existía la actualiza.
    /// </summary>
    public sealed class UpsertCashBoxSettingsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/v1/tenant/cashbox/settings", Handle)
               .WithName("UpsertCashBoxSettings")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Crea o actualiza el monto de apertura predeterminado de caja. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <summary>Cuerpo de la solicitud.</summary>
        /// <param name="DefaultOpeningAmount">Nuevo monto predeterminado de apertura. Debe ser mayor o igual a 0.</param>
        public record UpsertCashBoxSettingsRequest(decimal? DefaultOpeningAmount);

        private static async Task<IResult> Handle(
            UpsertCashBoxSettingsRequest? request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar cuerpo no nulo
            if (request == null)
            {
                return Results.BadRequest(new { Message = "La solicitud no puede estar vacía. Proporcione un JSON con el campo 'defaultOpeningAmount'." });
            }

            // 2. Validar campo obligatorio y rango
            if (!request.DefaultOpeningAmount.HasValue)
            {
                return Results.BadRequest(new { Message = "El campo 'defaultOpeningAmount' es obligatorio." });
            }

            if (request.DefaultOpeningAmount.Value < 0)
            {
                return Results.BadRequest(new { Message = "El monto de apertura predeterminado no puede ser negativo." });
            }

            // 3. Extraer tenant_id del administrador autenticado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(
                    new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // 4. Extraer user_id del administrador
            var userClaim = claimsPrincipal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                         ?? claimsPrincipal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userClaim) || !Guid.TryParse(userClaim, out var adminUserId))
            {
                return Results.Unauthorized();
            }

            // 5. Upsert: buscar configuración existente o crear una nueva
            var existing = await dbContext.CashBoxSettings
                .FirstOrDefaultAsync(s => s.TenantId == tenantId, ct);

            bool isNew = existing == null;

            if (isNew)
            {
                // Crear nueva configuración para el tenant
                var newSettings = new CashBoxSettings(tenantId, request.DefaultOpeningAmount.Value, adminUserId);
                dbContext.CashBoxSettings.Add(newSettings);
            }
            else
            {
                // Actualizar la configuración existente
                existing!.UpdateAmount(request.DefaultOpeningAmount.Value, adminUserId);
            }

            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                Message              = isNew
                    ? "Configuración de caja creada correctamente."
                    : "Configuración de caja actualizada correctamente.",
                TenantId             = tenantId,
                DefaultOpeningAmount = request.DefaultOpeningAmount.Value,
                UpdatedByUserId      = adminUserId
            });
        }
    }
}
