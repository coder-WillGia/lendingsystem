using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.PreviewCustomerAddress
{
    /// <summary>
    /// Consulta de aplicación para resolver una dirección a partir de coordenadas del mapa.
    ///
    /// Importante:
    /// - Latitude y Longitude deben llegar en grados decimales.
    /// - El frontend debe enviar estos valores tal como los selecciona el usuario en el mapa.
    /// - El backend se encarga de validar rangos y consultar el servicio de reverse geocoding.
    /// </summary>
    public sealed record PreviewCustomerAddressQuery(
        double Latitude,
        double Longitude
    ) : IRequest<Result<PreviewCustomerAddressResult>>;
}
