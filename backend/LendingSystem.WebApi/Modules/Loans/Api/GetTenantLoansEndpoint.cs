using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Application.GetTenantLoans;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public class GetTenantLoansEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/tenant/loans", Handle)
               .WithName("GetTenantLoans")
               .WithTags("Loans")
               .RequirePermission("loans.read")
               .WithSummary("Lista todos los préstamos del tenant de forma paginada. Si no se envían 'page' y 'pageSize', devuelve la primera página con 10 registros por defecto.")
               .Produces<PagedResult<TenantLoanListItemDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            /// <param name="page">[Opcional] Número de página. Por defecto: 1.</param>
            [FromQuery] int? page,
            /// <param name="pageSize">[Opcional] Registros por página. Rango: 1-100. Por defecto: 10.</param>
            [FromQuery] int? pageSize,
            ClaimsPrincipal claimsPrincipal,
            IMediator mediator,
            CancellationToken ct)
        {
            // Resolver tenant_id del usuario logueado
            var tenantIdClaim = claimsPrincipal.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return Results.Unauthorized();
            }

            int pageNumber = (page ?? 1) <= 0 ? 1 : (page ?? 1);
            int size = (pageSize ?? 10) <= 0 ? 10 : (pageSize ?? 10);

            var result = await mediator.Send(new GetTenantLoansQuery(tenantId, pageNumber, size), ct);
            return Results.Ok(result);
        }
    }
}
