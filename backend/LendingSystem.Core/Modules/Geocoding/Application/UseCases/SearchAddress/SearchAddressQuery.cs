using LendingSystem.Core.Modules.Geocoding.Domain.Models;
using LendingSystem.Core.Modules.Geocoding.Application.UseCases;
using MediatR;

namespace LendingSystem.Core.Modules.Geocoding.Application.UseCases.SearchAddress
{
    public record SearchAddressQuery(string Address) : IRequest<Result<GeocodingResult>>;
}
