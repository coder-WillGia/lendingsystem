using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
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
               .WithSummary("Lista todas las configuraciones de plazos e intereses activas en el sistema.")
               .Produces<List<LoanConfigurationDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            IMediator mediator,
            CancellationToken ct)
        {
            var result = await mediator.Send(new GetLoanConfigurationsQuery(), ct);
            return Results.Ok(result);
        }
    }
}
