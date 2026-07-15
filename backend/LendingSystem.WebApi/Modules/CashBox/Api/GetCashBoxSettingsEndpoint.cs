using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.CashBox.Api
{
    /// <summary>
    /// Obtiene la configuración de apertura de caja del tenant autenticado.
    /// Si aún no existe configuración, devuelve el monto predeterminado de 0.00.
    /// </summary>
    public sealed class GetCashBoxSettingsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/cashbox/settings", Handle)
               .WithName("GetCashBoxSettings")
               .WithTags("CashBox")
               .RequirePermission("collectors.manage")
               .WithSummary("Obtiene el monto de apertura predeterminado de caja configurado para la empresa. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id del administrador autenticado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(
                    new { Message = "No se pudo identificar la empresa (Tenant) en la sesión del administrador." },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // 2. Buscar la configuración del tenant (ignorar filtro global de tenant para esta lectura directa)
            var settings = await dbContext.CashBoxSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.TenantId == tenantId, ct);

            // 3. Si no existe configuración aún, devolver defaults sin error
            if (settings == null)
            {
                return Results.Ok(new
                {
                    TenantId        = tenantId,
                    DefaultOpeningAmount = 0.00m,
                    IsConfigured    = false,
                    UpdatedByUserId = (Guid?)null,
                    UpdatedAt       = (DateTime?)null
                });
            }

            return Results.Ok(new
            {
                TenantId             = settings.TenantId,
                DefaultOpeningAmount = settings.DefaultOpeningAmount,
                IsConfigured         = true,
                UpdatedByUserId      = settings.UpdatedByUserId,
                UpdatedAt            = settings.UpdatedAt
            });
        }
    }
}
