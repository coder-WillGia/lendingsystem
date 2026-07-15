using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetNearbyCustomers
{
    /// <summary>
    /// Manejador para listar clientes cercanos ordenados por proximidad.
    /// También verifica si el cobrador logueado está a menos de 100m de su cliente reservado,
    /// extendiendo automáticamente la reserva en la base de datos (Keep-Alive por Proximidad).
    /// </summary>
    public sealed class GetNearbyCustomersQueryHandler : IRequestHandler<GetNearbyCustomersQuery, PagedResult<NearbyCustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetNearbyCustomersQueryHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<NearbyCustomerDto>> Handle(GetNearbyCustomersQuery request, CancellationToken cancellationToken)
        {
            // 1. Validar y extender reserva por proximidad (si el cobrador está logueado)
            CustomerReservation? recentReservation = null;

            if (request.CurrentCollectorId.HasValue)
            {
                recentReservation = await _customerRepository.GetRecentReservationForCollectorAsync(
                    request.TenantId,
                    request.CurrentCollectorId.Value,
                    cancellationToken
                );

                if (recentReservation != null)
                {
                    var customer = await _customerRepository.GetByIdAsync(
                        request.TenantId,
                        recentReservation.CustomerId,
                        cancellationToken
                    );

                    if (customer != null && customer.Location != null)
                    {
                        double distance = CalculateDistanceInMeters(
                            request.Latitude,
                            request.Longitude,
                            customer.Location.Latitude,
                            customer.Location.Longitude
                        );

                        // Si el cobrador se encuentra a 100 metros o menos del cliente, auto-extiende la reserva por 15 minutos
                        if (distance <= 100.0)
                        {
                            recentReservation.Extend(15);
                            await _unitOfWork.SaveChangesAsync(cancellationToken);
                        }
                    }
                }
            }

            // 2. Ejecutar la paginación y búsqueda
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (details, totalCount) = await _customerRepository.GetNearbyCustomersWithActiveLoansAsync(
                request.TenantId,
                request.CurrentCollectorId,
                request.Latitude,
                request.Longitude,
                request.RadiusInMeters,
                page,
                pageSize,
                cancellationToken
            );

            // 3. Mapear a DTOs de presentación, calculando los permisos de cobro en ruta
            var dtos = details.Select(d => {
                bool isReserved = recentReservation != null && recentReservation.CustomerId == d.CustomerId && recentReservation.ExpiresAt > DateTime.UtcNow;
                bool canCollect = false;
                bool requiresOverride = false;

                if (isReserved && recentReservation != null)
                {
                    // Se puede cobrar si la distancia es menor de 100 metros, o si el cobrador tiene la exención (permiso remoto) activa
                    canCollect = d.DistanceInMeters <= 100.0 || recentReservation.AllowRemotePayment;
                    // Requiere pedir exención si la distancia es mayor de 100m y no se ha autorizado el cobro remoto aún
                    requiresOverride = d.DistanceInMeters > 100.0 && !recentReservation.AllowRemotePayment;
                }

                return new NearbyCustomerDto(
                    d.CustomerId,
                    d.FullName,
                    d.NationalId,
                    d.PhoneNumber,
                    d.Address,
                    d.Latitude,
                    d.Longitude,
                    d.DistanceInMeters,
                    d.ActiveLoansCount,
                    d.TotalOutstandingBalance,
                    d.IsReservedByMe,
                    CanCollectPayment: canCollect,
                    RequiresRemotePaymentOverride: requiresOverride
                );
            }).ToList();

            return PagedResult<NearbyCustomerDto>.Create(dtos, totalCount, page, pageSize);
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
