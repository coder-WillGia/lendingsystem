using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Geocoding.Application.UseCases;
using LendingSystem.Core.Modules.Geocoding.Application.UseCases.SearchAddress;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Geocoding.Api
{
    public sealed class SearchAddressEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/v1/geocoding/search", Handle)
               .WithName("SearchGeocodingAddress")
               .WithTags("Geocoding")
               .RequirePermission("customers.create")
               .WithSummary("Convierte una dirección de texto en coordenadas geográficas de Latitud y Longitud.")
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> Handle(
            [FromQuery] string address,
            IMediator mediator,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return Results.BadRequest(new { Message = "La dirección de búsqueda no puede estar vacía. Por favor, ingresa una dirección física válida." });
            }

            var query = new SearchAddressQuery(address);
            var result = await mediator.Send(query, ct);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return Results.BadRequest(new { Message = result.ErrorMessage });
        }
    }
}
