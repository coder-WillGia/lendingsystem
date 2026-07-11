using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Geocoding.Domain.Models;
using LendingSystem.Core.Modules.Geocoding.Domain.Repositories;
using LendingSystem.Core.Modules.Geocoding.Application.UseCases;
using MediatR;

namespace LendingSystem.Core.Modules.Geocoding.Application.UseCases.SearchAddress
{
    public sealed class SearchAddressQueryHandler : IRequestHandler<SearchAddressQuery, Result<GeocodingResult>>
    {
        private readonly IGeocodingService _geocodingService;

        public SearchAddressQueryHandler(IGeocodingService geocodingService)
        {
            _geocodingService = geocodingService;
        }

        public async Task<Result<GeocodingResult>> Handle(SearchAddressQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Address))
            {
                return Result<GeocodingResult>.Failure(
                    ResultErrorType.ValidationError,
                    "La dirección a buscar no puede estar vacía.");
            }

            var result = await _geocodingService.SearchAddressAsync(request.Address.Trim(), cancellationToken);

            if (result == null)
            {
                return Result<GeocodingResult>.Failure(
                    ResultErrorType.ValidationError,
                    "No se pudo resolver la dirección ingresada a coordenadas.");
            }

            return Result<GeocodingResult>.Success(result);
        }
    }
}
