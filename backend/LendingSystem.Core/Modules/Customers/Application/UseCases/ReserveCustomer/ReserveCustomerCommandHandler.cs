using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.ReserveCustomer
{
    public sealed class ReserveCustomerCommandHandler : IRequestHandler<ReserveCustomerCommand, Result<bool>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReserveCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(ReserveCustomerCommand request, CancellationToken cancellationToken)
        {
            // 1. Calcular duración dinámica si se proporcionan coordenadas del cobrador
            int calculatedDuration = request.DurationInMinutes;

            if (request.CollectorLatitude.HasValue && request.CollectorLongitude.HasValue)
            {
                var customer = await _customerRepository.GetByIdAsync(request.TenantId, request.CustomerId, cancellationToken);
                if (customer?.Location != null)
                {
                    double distance = CalculateDistanceInMeters(
                        request.CollectorLatitude.Value,
                        request.CollectorLongitude.Value,
                        customer.Location.Latitude,
                        customer.Location.Longitude
                    );

                    // Velocidad estimada en tránsito urbano: 30 km/h = 500 metros por minuto
                    double travelTimeMinutes = distance / 500.0;

                    // Agregar 40% de holgura para imprevistos / tráfico
                    double timeWithMargin = travelTimeMinutes * 1.4;

                    // Redondear y acotar entre un mínimo de 15 minutos y máximo de 60 minutos
                    calculatedDuration = (int)Math.Clamp(Math.Round(timeWithMargin), 15, 60);
                }
            }

            // 2. Verificar si ya existe una reserva activa para este cliente
            var activeReservation = await _customerRepository.GetActiveReservationAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (activeReservation != null)
            {
                // Si la reserva activa pertenece a otro cobrador, devolvemos un conflicto
                if (activeReservation.CollectorId != request.CollectorId)
                {
                    return Result<bool>.Failure(
                        ResultErrorType.Conflict,
                        "Este cliente ya se encuentra reservado en ruta por otro cobrador."
                    );
                }

                // Si la reserva activa es del mismo cobrador, extendemos la duración
                activeReservation.Extend(calculatedDuration);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Result<bool>.Success(true);
            }

            // 3. Si no hay reserva activa, creamos una nueva
            var newReservation = new CustomerReservation(
                request.TenantId,
                request.CustomerId,
                request.CollectorId,
                calculatedDuration
            );

            await _customerRepository.AddReservationAsync(newReservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }

        private static double CalculateDistanceInMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadius = 6371000; // en metros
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
