using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetActiveApk;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.ApkBuilds.Api
{
    /// <summary>
    /// Endpoint para consultar la información de la APK activa y vigente de un cobrador.
    /// </summary>
    public sealed class GetActiveApkEndpoint : IEndpoint
    {
        /// <summary>
        /// Mapea la ruta GET y la asocia al handler correspondiente.
        /// </summary>
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/collectors/{collectorId:guid}/active-apk", Handle)
               .WithName("GetActiveApk")
               .WithTags("ApkBuilds")
               .RequireAuthorization();
        }

        /// <summary>
        /// Maneja la petición HTTP para consultar la APK activa.
        /// </summary>
        /// <param name="collectorId">ID único del cobrador.</param>
        /// <param name="user">Objeto ClaimsPrincipal con el contexto del usuario autenticado.</param>
        /// <param name="mediator">Servicio Mediator para enviar la consulta al Core.</param>
        /// <param name="ct">Token de cancelación de la petición.</param>
        private static async Task<IResult> Handle(
            Guid collectorId,
            ClaimsPrincipal user,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // Extraer el Tenant ID de los claims del token JWT
            var tenantIdClaim = user.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            var query = new GetActiveApkQuery(tenantId, collectorId);
            var result = await mediator.Send(query, ct);

            // Validar errores devueltos por el Core (ej: cobrador no encontrado)
            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ResultErrorType.NotFound => Results.NotFound(new { Message = result.ErrorMessage }),
                    ResultErrorType.Unauthorized => Results.Forbid(),
                    _ => Results.BadRequest(new { Message = result.ErrorMessage })
                };
            }

            // Si el cobrador nunca ha solicitado compilaciones de APK
            if (result.Value == null)
            {
                return Results.Ok(new
                {
                    Message = "Este cobrador no tiene ninguna solicitud de APK registrada."
                });
            }

            // Retornar los detalles del APK activo
            return Results.Ok(result.Value);
        }
    }
}
