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
using LendingSystem.Core.Modules.Loans.Domain.Entities;
using LendingSystem.WebApi.Modules.Shared.Api;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    /// <summary>
    /// Endpoint para que el Administrador cree una nueva configuración de plan de préstamo.
    /// Solo los usuarios con permiso 'collectors.manage' pueden ejecutarlo.
    /// </summary>
    public sealed class CreateLoanConfigurationEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/v1/loan-configurations", Handle)
               .WithName("CreateLoanConfiguration")
               .WithTags("Loans")
               .RequirePermission("collectors.manage")
               .WithSummary("Crea una nueva configuración de plan de préstamo (plazo e interés). Exclusivo para Administradores.")
               .Produces(StatusCodes.Status201Created)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status409Conflict)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        /// <summary>
        /// Cuerpo de la solicitud para crear un nuevo plan de préstamo.
        /// </summary>
        /// <param name="TermInDays">Plazo del préstamo en días. Obligatorio, mayor que cero.</param>
        /// <param name="InterestRate">Tasa de interés en porcentaje (ej: 8.50 para 8.50%). Obligatorio, mayor que cero y máximo 100.</param>
        public record CreateLoanConfigurationRequest(int? TermInDays, decimal? InterestRate);

        private static async Task<IResult> Handle(
            [FromBody] CreateLoanConfigurationRequest? request,
            ClaimsPrincipal claimsPrincipal,
            ApplicationDbContext dbContext,
            CancellationToken ct)
        {
            // 1. Validar que el cuerpo de la solicitud no sea nulo
            if (request == null)
            {
                return Results.BadRequest(new { Message = "La solicitud no puede estar vacía. Debe enviar un JSON válido en el cuerpo." });
            }

            // 2. Validar campo 'termInDays': obligatorio y mayor que cero
            if (!request.TermInDays.HasValue || request.TermInDays.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El campo 'termInDays' es obligatorio y debe ser mayor que cero." });
            }

            // 3. Validar campo 'interestRate': obligatorio, mayor que cero y no mayor al 100%
            if (!request.InterestRate.HasValue || request.InterestRate.Value <= 0)
            {
                return Results.BadRequest(new { Message = "El campo 'interestRate' es obligatorio y debe ser mayor que cero." });
            }

            if (request.InterestRate.Value > 100)
            {
                return Results.BadRequest(new { Message = "El campo 'interestRate' no puede superar el 100%." });
            }

            // 4. Verificar que no exista ya un plan activo con el mismo plazo (evitar duplicados)
            var alreadyExists = await dbContext.LoanConfigurations
                .AnyAsync(c => c.TermInDays == request.TermInDays.Value && c.IsActive, ct);

            if (alreadyExists)
            {
                return Results.Conflict(new
                {
                    Message = $"Ya existe un plan activo con un plazo de {request.TermInDays.Value} días. Modifique el existente o use un plazo diferente."
                });
            }

            // 5. Crear la nueva configuración de préstamo
            var newConfig = new LoanConfiguration(
                Guid.CreateVersion7(),
                request.TermInDays.Value,
                request.InterestRate.Value,
                isActive: true
            );

            dbContext.LoanConfigurations.Add(newConfig);
            await dbContext.SaveChangesAsync(ct);

            return Results.Created($"/api/v1/loan-configurations/{newConfig.Id}", new
            {
                Message = "Plan de préstamo creado correctamente.",
                Id = newConfig.Id,
                TermInDays = newConfig.TermInDays,
                InterestRate = newConfig.InterestRate,
                IsActive = newConfig.IsActive,
                CreatedAt = newConfig.CreatedAt
            });
        }
    }
}
