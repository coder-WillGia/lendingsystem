using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetActiveRoute
{
    /// <summary>
    /// Manejador para obtener la ruta de cobro activa en este momento para un cobrador.
    /// Si el cobrador está a menos de 100 metros del cliente, el sistema renueva/extiende la reserva
    /// automáticamente por 15 minutos (Keep-Alive de Proximidad).
    /// </summary>
    public sealed class GetActiveRouteQueryHandler : IRequestHandler<GetActiveRouteQuery, Result<ActiveRouteDto?>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetActiveRouteQueryHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ActiveRouteDto?>> Handle(GetActiveRouteQuery request, CancellationToken cancellationToken)
        {
            // --- VALIDACIONES DE ENTRADA ---
            if (request.TenantId == Guid.Empty)
            {
                return Result<ActiveRouteDto?>.Failure(ResultErrorType.ValidationError, "El ID de la empresa (Tenant) no puede estar vacío.");
            }
            if (request.CollectorId == Guid.Empty)
            {
                return Result<ActiveRouteDto?>.Failure(ResultErrorType.ValidationError, "El ID del cobrador no puede estar vacío.");
            }

            // 1. Cargar reserva reciente (puede estar activa o recién expirada hace menos de 15 minutos)
            var recentReservation = await _customerRepository.GetRecentReservationForCollectorAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (recentReservation == null)
            {
                return Result<ActiveRouteDto?>.Success(null);
            }

            // 2. Cargar los datos del cliente para validar coordenadas y distancias
            var customer = await _customerRepository.GetByIdAsync(request.TenantId, recentReservation.CustomerId, cancellationToken);
            if (customer == null)
            {
                return Result<ActiveRouteDto?>.Success(null);
            }

            double? collectorDistance = null;

            // 3. Keep-Alive por Proximidad (100 metros)
            if (request.CollectorLatitude.HasValue && request.CollectorLongitude.HasValue && customer.Location != null)
            {
                double distance = CalculateDistanceInMeters(
                    request.CollectorLatitude.Value,
                    request.CollectorLongitude.Value,
                    customer.Location.Latitude,
                    customer.Location.Longitude
                );

                collectorDistance = distance;

                // Si está a 100 metros o menos, extendemos o restauramos el bloqueo por 15 minutos más
                if (distance <= 100.0)
                {
                    recentReservation.Extend(15);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
            }

            // 4. Si la reserva ya expiró (y no fue revivida/extendida por la validación de proximidad anterior), la tratamos como nula
            if (recentReservation.ExpiresAt <= DateTime.UtcNow)
            {
                return Result<ActiveRouteDto?>.Success(null);
            }

            // 5. Cargar los detalles consolidados de la ruta activa desde el repositorio
            var detail = await _customerRepository.GetActiveRouteForCollectorAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (detail == null)
            {
                return Result<ActiveRouteDto?>.Success(null);
            }

            // 6. Calcular dinámicamente los minutos remanentes del bloqueo
            var utcNow = DateTime.UtcNow;
            int remainingMinutes = 0;
            if (detail.ExpiresAt > utcNow)
            {
                var diff = detail.ExpiresAt - utcNow;
                remainingMinutes = (int)Math.Max(0, Math.Round(diff.TotalMinutes));
            }

            // 7. Calcular los permisos de cobro en base a la cercanía y permisos
            bool canCollect = false;
            bool requiresOverride = false;

            if (collectorDistance.HasValue)
            {
                canCollect = collectorDistance.Value <= 100.0 || recentReservation.AllowRemotePayment;
                requiresOverride = collectorDistance.Value > 100.0 && !recentReservation.AllowRemotePayment;
            }
            else
            {
                // Si no se pasaron las coordenadas en la consulta actual:
                canCollect = recentReservation.AllowRemotePayment;
                requiresOverride = !recentReservation.AllowRemotePayment;
            }

            // 8. Retornar DTO de éxito
            var dto = new ActiveRouteDto(
                CustomerId: detail.CustomerId,
                FullName: detail.FullName,
                PhoneNumber: detail.PhoneNumber,
                Address: detail.Address,
                Latitude: detail.Latitude,
                Longitude: detail.Longitude,
                ExpiresAt: detail.ExpiresAt,
                RemainingMinutes: remainingMinutes,
                ActiveLoansCount: detail.ActiveLoansCount,
                TotalOutstandingBalance: detail.TotalOutstandingBalance,
                CanCollectPayment: canCollect,
                RequiresRemotePaymentOverride: requiresOverride
            );

            return Result<ActiveRouteDto?>.Success(dto);
        }

        /// <summary>
        /// Calcula la distancia geodésica entre dos puntos en metros usando la fórmula de Haversine.
        /// </summary>
        private static double CalculateDistanceInMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadius = 6371000;
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Asin(Math.Min(1.0, Math.Sqrt(a)));
            return EarthRadius * c;
        }

        private static double ToRadians(double val)
        {
            return (Math.PI / 180) * val;
        }
    }
}
