using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Infrastructure.Persistence;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    /// <summary>
    /// Endpoint para que el Administrador elimine una configuración de plan de préstamo.
    /// Solo los usuarios con permiso 'collectors.manage' pueden ejecutarlo.
    /// Un plan no puede eliminarse si existen préstamos activos que lo referencian.
    /// </summary>
    public sealed class DeleteLoanConfigurationEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/v1/loan-configurations/{id:guid}", Handle)
               .WithName("DeleteLoanConfiguration")
               .WithTags("Loans")
               .RequirePermission("collectors.manage")
               .WithSummary("Elimina una configuración de plan de préstamo. No se permite si hay préstamos activos que lo usen. Exclusivo para Administradores.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status404NotFound)
               .Produces(StatusCodes.Status409Conflict)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            Guid id,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar que el ID no sea un GUID vacío
            if (id == Guid.Empty)
            {
                return Results.BadRequest(new { Message = "El identificador del plan de préstamo no puede ser un GUID vacío." });
            }

            // 2. Buscar la configuración en la base de datos
            var config = await dbContext.LoanConfigurations
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (config == null)
            {
                return Results.NotFound(new { Message = $"No se encontró ningún plan de préstamo con el ID '{id}'." });
            }

            // 3. Verificar que no existan préstamos activos que referencien este plan.
            //    Eliminar un plan en uso causaría inconsistencia histórica en los registros.
            var hasActiveLoans = await dbContext.Loans
                .AnyAsync(l => l.LoanConfigId == id && !l.IsDeleted, ct);

            if (hasActiveLoans)
            {
                return Results.Conflict(new
                {
                    Message = $"No se puede eliminar el plan de {config.TermInDays} días porque tiene préstamos activos asociados. Desactive el plan en su lugar."
                });
            }

            // 4. Eliminar el plan de configuración
            dbContext.LoanConfigurations.Remove(config);
            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new
            {
                Message = $"El plan de préstamo de {config.TermInDays} días con tasa {config.InterestRate}% fue eliminado correctamente.",
                Id = config.Id,
                TermInDays = config.TermInDays,
                InterestRate = config.InterestRate
            });
        }
    }
}
