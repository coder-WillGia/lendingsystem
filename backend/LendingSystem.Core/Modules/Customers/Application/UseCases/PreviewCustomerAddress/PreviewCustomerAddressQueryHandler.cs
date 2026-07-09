using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.PreviewCustomerAddress
{
    /// <summary>
    /// Caso de uso encargado de transformar coordenadas en una dirección legible para el usuario.
    ///
    /// Este handler centraliza la lógica para que:
    /// - el frontend no conozca cómo se resuelve la dirección,
    /// - el endpoint HTTP no dependa directamente de infraestructura,
    /// - la funcionalidad respete la arquitectura hexagonal y vertical slicing.
    /// </summary>
    public sealed class PreviewCustomerAddressQueryHandler
        : IRequestHandler<PreviewCustomerAddressQuery, Result<PreviewCustomerAddressResult>>
    {
        private readonly IReverseGeocodingService _reverseGeocodingService;

        public PreviewCustomerAddressQueryHandler(IReverseGeocodingService reverseGeocodingService)
        {
            _reverseGeocodingService = reverseGeocodingService;
        }

        public async Task<Result<PreviewCustomerAddressResult>> Handle(
            PreviewCustomerAddressQuery request,
            CancellationToken cancellationToken)
        {
            // 1. Validar que la latitud no sea NaN ni Infinity.
            //    Esto protege la lógica de dominio incluso si otro adaptador distinto al endpoint HTTP
            //    intentara reutilizar este caso de uso con datos corruptos.
            if (double.IsNaN(request.Latitude) || double.IsInfinity(request.Latitude))
            {
                return Result<PreviewCustomerAddressResult>.Failure(
                    ResultErrorType.ValidationError,
                    "La latitud enviada no tiene un formato numérico válido.");
            }

            // 2. Validar que la longitud no sea NaN ni Infinity.
            if (double.IsNaN(request.Longitude) || double.IsInfinity(request.Longitude))
            {
                return Result<PreviewCustomerAddressResult>.Failure(
                    ResultErrorType.ValidationError,
                    "La longitud enviada no tiene un formato numérico válido.");
            }

            // 3. Validar rango geográfico permitido para latitud.
            //    Valores fuera de [-90, 90] nunca deben consultarse al proveedor externo.
            if (request.Latitude < -90 || request.Latitude > 90)
            {
                return Result<PreviewCustomerAddressResult>.Failure(
                    ResultErrorType.ValidationError,
                    "La latitud enviada está fuera del rango permitido. Debe estar entre -90 y 90.");
            }

            // 4. Validar rango geográfico permitido para longitud.
            //    Valores fuera de [-180, 180] se rechazan antes de llegar a infraestructura.
            if (request.Longitude < -180 || request.Longitude > 180)
            {
                return Result<PreviewCustomerAddressResult>.Failure(
                    ResultErrorType.ValidationError,
                    "La longitud enviada está fuera del rango permitido. Debe estar entre -180 y 180.");
            }

            // 5. Resolver la dirección usando el puerto de aplicación.
            //    La implementación concreta vive en infraestructura y puede cambiar sin tocar este caso de uso.
            var address = await _reverseGeocodingService.GetAddressFromCoordinatesAsync(
                request.Latitude,
                request.Longitude,
                cancellationToken);

            // 6. Si el proveedor no pudo devolver una dirección útil, responder con error controlado.
            //    Esto evita que frontend asuma que la dirección fue resuelta correctamente.
            if (string.IsNullOrWhiteSpace(address))
            {
                return Result<PreviewCustomerAddressResult>.Failure(
                    ResultErrorType.ValidationError,
                    "No se pudo resolver una dirección para la ubicación seleccionada. Verifica que el punto marcado sea válido e inténtalo nuevamente.");
            }

            // 7. Devolver la dirección lista para ser mostrada en:
            //    - formularios de creación,
            //    - formularios de edición,
            //    - futuras pantallas donde se necesite previsualización de ubicación.
            return Result<PreviewCustomerAddressResult>.Success(
                new PreviewCustomerAddressResult(
                    Address: address,
                    Latitude: request.Latitude,
                    Longitude: request.Longitude));
        }
    }
}
