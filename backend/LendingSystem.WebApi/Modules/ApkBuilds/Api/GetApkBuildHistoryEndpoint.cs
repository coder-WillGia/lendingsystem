using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases;
using LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkBuildHistory;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.ApkBuilds.Api
{
    /// <summary>
    /// Endpoint para consultar el historial de compilaciones de APK de un cobrador específico de forma paginada.
    /// </summary>
    public sealed class GetApkBuildHistoryEndpoint : IEndpoint
    {
        /// <summary>
        /// Mapea la ruta GET y la asocia al handler correspondiente para el historial.
        /// </summary>
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/collectors/{collectorId:guid}/apk-builds/history", Handle)
               .WithName("GetApkBuildHistory")
               .WithTags("ApkBuilds")
               .RequireAuthorization();
        }

        /// <summary>
        /// Maneja la petición HTTP para consultar el historial paginado de APKs.
        /// </summary>
        /// <param name="collectorId">ID único del cobrador.</param>
        /// <param name="page">Número de página (opcional, por defecto 1).</param>
        /// <param name="pageSize">Tamaño de la página (opcional, por defecto 10).</param>
        /// <param name="user">Objeto ClaimsPrincipal con el contexto del usuario autenticado.</param>
        /// <param name="mediator">Servicio Mediator para enviar la consulta al Core.</param>
        /// <param name="ct">Token de cancelación de la petición.</param>
        private static async Task<IResult> Handle(
            Guid collectorId,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ClaimsPrincipal user,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Extraer el Tenant ID de los claims del token JWT
            var tenantIdClaim = user.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            // 2. Establecer valores por defecto para paginación si se omiten o son inválidos
            int pageNumberValue = page ?? 1;
            int pageSizeValue = pageSize ?? 10;

            if (pageNumberValue < 1)
            {
                return Results.BadRequest(new { Message = "El parámetro 'page' debe ser mayor o igual a 1." });
            }

            if (pageSizeValue < 1 || pageSizeValue > 100)
            {
                return Results.BadRequest(new { Message = "El parámetro 'pageSize' debe estar entre 1 y 100." });
            }

            // 3. Enviar la consulta paginada al Core
            var query = new GetApkBuildHistoryQuery(tenantId, collectorId, pageNumberValue, pageSizeValue);
            var result = await mediator.Send(query, ct);

            // 4. Validar errores devueltos por el Core (ej: cobrador no encontrado)
            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ResultErrorType.NotFound => Results.NotFound(new { Message = result.ErrorMessage }),
                    ResultErrorType.Unauthorized => Results.Forbid(),
                    _ => Results.BadRequest(new { Message = result.ErrorMessage })
                };
            }

            // Retornar la lista paginada de compilaciones de APK
            return Results.Ok(result.Value);
        }
    }
}
