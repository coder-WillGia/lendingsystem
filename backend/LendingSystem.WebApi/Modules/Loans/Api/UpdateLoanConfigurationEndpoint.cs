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
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    /// <summary>
    /// Endpoint para que el Administrador actualice la tasa de interés
    /// y el plazo de una configuración de préstamo existente.
    /// </summary>
    public sealed class UpdateLoanConfigurationEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/v1/loan-configurations/{id:guid}", Handle)
               .WithName("UpdateLoanConfiguration")
               .WithTags("Loans")
               .RequirePermission("collectors.manage")
               .WithSummary("Actualiza la tasa de interés y el estado activo de una configuración de préstamo. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status404NotFound)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <param name="TermInDays">Plazo del préstamo en días.</param>
        /// <param name="InterestRate">Nueva tasa de interés (porcentaje, ej: 8.50 para 8.50%).</param>
        /// <param name="IsActive">Si la configuración está activa y disponible para nuevos préstamos.</param>
        public record UpdateLoanConfigurationRequest(int? TermInDays, decimal? InterestRate, bool? IsActive);

        private static async Task<IResult> Handle(
            Guid id,
            [FromBody] UpdateLoanConfigurationRequest? request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar cuerpo no nulo
            if (request == null)
            {
                return Results.BadRequest(new { Message = "La solicitud no puede estar vacía." });
            }

            // 2. Validar campos
            if (!request.TermInDays.HasValue || request.TermInDays.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El campo 'termInDays' es obligatorio y debe ser mayor que cero." });
            }

            if (!request.InterestRate.HasValue || request.InterestRate.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El campo 'interestRate' es obligatorio y debe ser mayor que cero." });
            }

            if (request.InterestRate.Value > 100)
            {
                return Results.BadRequest(new { Message = "El campo 'interestRate' no puede superar el 100%." });
            }

            if (!request.IsActive.HasValue)
            {
                return Results.BadRequest(new { Message = "El campo 'isActive' es obligatorio." });
            }

            // 3. Buscar la configuración en BD
            var config = await dbContext.LoanConfigurations
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (config == null)
            {
                return Results.NotFound(new { Message = $"No se encontró la configuración de préstamo con ID '{id}'." });
            }

            // 4. Aplicar cambios mediante el método de dominio
            config.Update(request.TermInDays.Value, request.InterestRate.Value, request.IsActive.Value);
            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                Message = "Configuración de préstamo actualizada correctamente.",
                Id = config.Id,
                TermInDays = config.TermInDays,
                InterestRate = config.InterestRate,
                IsActive = config.IsActive,
                UpdatedAt = config.UpdatedAt
            });
        }
    }
}
