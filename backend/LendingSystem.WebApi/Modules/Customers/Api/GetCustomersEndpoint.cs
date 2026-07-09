using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.UseCases.GetTenantCustomers;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.WebApi.Modules.Customers.Api
{
    public sealed class GetCustomersEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/customers", Handle)
               .WithName("GetTenantCustomers")
               .WithTags("Customers")
               .RequirePermission("customers.read")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ClaimsPrincipal claimsPrincipal,
            [FromServices] IMediator mediator,
            CancellationToken ct)
        {
            // 1. Extraer tenant_id desde el JWT del usuario logueado
            var tenantClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                return Results.Json(
                    new { Message = "No se pudo identificar la empresa del administrador autenticado." },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // Establecer valores por defecto para paginación si se envían nulos o <= 0
            int pageNumber = (page ?? 1) <= 0 ? 1 : (page ?? 1);
            int size = (pageSize ?? 10) <= 0 ? 10 : (pageSize ?? 10);

            // 2. Enviar consulta a la arquitectura hexagonal (Core) usando MediatR
            var query = new GetTenantCustomersQuery(tenantId, pageNumber, size);
            var result = await mediator.Send(query, ct);

            return Results.Ok(result);
        }
    }
}
