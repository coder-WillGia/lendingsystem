using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Loans.Api
{
    public class GetLoanConfigurationsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/loan-configurations", Handle)
               .WithName("GetLoanConfigurations")
               .WithTags("Loans")
               .RequirePermission("loans.create")
               .WithSummary("Lista todas las configuraciones de plazos e intereses activas en el sistema de forma paginada.")
               .Produces<PagedResult<LoanConfigurationDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            IMediator mediator,
            CancellationToken ct)
        {
            int pageNumber = (page ?? 1) <= 0 ? 1 : (page ?? 1);
            int size = (pageSize ?? 10) <= 0 ? 10 : (pageSize ?? 10);

            var result = await mediator.Send(new GetLoanConfigurationsQuery(pageNumber, size), ct);
            return Results.Ok(result);
        }
    }
}
