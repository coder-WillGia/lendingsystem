using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.ReserveCustomer
{
    /// <summary>
    /// Manejador para procesar la reservación de un cliente para cobro en ruta.
    /// Valida que el cobrador no tenga otras rutas activas y calcula la duración con un 40% de holgura.
    /// </summary>
    public sealed class ReserveCustomerCommandHandler : IRequestHandler<ReserveCustomerCommand, Result<ReserveCustomerResult>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReserveCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ReserveCustomerResult>> Handle(ReserveCustomerCommand request, CancellationToken cancellationToken)
        {
            // --- VALIDACIONES DE ENTRADA ---
            if (request.TenantId == Guid.Empty)
            {
                return Result<ReserveCustomerResult>.Failure(ResultErrorType.ValidationError, "El ID de la empresa (Tenant) no puede estar vacío.");
            }
            if (request.CustomerId == Guid.Empty)
            {
                return Result<ReserveCustomerResult>.Failure(ResultErrorType.ValidationError, "El ID del cliente no puede estar vacío.");
            }
            if (request.CollectorId == Guid.Empty)
            {
                return Result<ReserveCustomerResult>.Failure(ResultErrorType.ValidationError, "El ID del cobrador no puede estar vacío.");
            }

            // 1. Obtener y validar la existencia del cliente
            var customer = await _customerRepository.GetByIdAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (customer == null)
            {
                return Result<ReserveCustomerResult>.Failure(
                    ResultErrorType.NotFound,
                    "El cliente especificado no existe o no pertenece a tu empresa."
                );
            }

            // 2. Calcular distancia lineal y duración dinámica (si se proveen las coordenadas actuales del colector)
            double distance = 0.0;
            int travelTimeMinutes = 0;
            int calculatedDuration = request.DurationInMinutes;

            if (request.CollectorLatitude.HasValue && request.CollectorLongitude.HasValue && customer.Location != null)
            {
                distance = CalculateDistanceInMeters(
                    request.CollectorLatitude.Value,
                    request.CollectorLongitude.Value,
                    customer.Location.Latitude,
                    customer.Location.Longitude
                );

                // Velocidad promedio en ciudad: 30 km/h = 500 metros por minuto
                double exactTravelTime = distance / 500.0;
                travelTimeMinutes = (int)Math.Round(exactTravelTime);

                // 40% de holgura de tiempo extra
                double timeWithMargin = exactTravelTime * 1.4;
                calculatedDuration = (int)Math.Clamp(Math.Round(timeWithMargin), 15, 60);
            }

            // 3. Regla de Negocio: Un cobrador solo puede ir a un cliente a la vez (un único bloqueo activo)
            // Consultamos si el cobrador tiene alguna otra reserva de cliente activa en este momento
            var activeCollectorReservation = await _customerRepository.GetActiveReservationForCollectorAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (activeCollectorReservation != null && activeCollectorReservation.CustomerId != request.CustomerId)
            {
                // Cargamos el nombre del cliente para informarle al cobrador en el mensaje de error
                var otherCustomer = await _customerRepository.GetByIdAsync(request.TenantId, activeCollectorReservation.CustomerId, cancellationToken);
                string otherCustomerName = otherCustomer?.Name ?? "otro cliente";

                return Result<ReserveCustomerResult>.Failure(
                    ResultErrorType.Conflict,
                    $"No puedes iniciar otra ruta porque ya tienes una ruta activa hacia el cliente {otherCustomerName}. Debes cobrar o cancelar tu ruta actual primero."
                );
            }

            // 4. Verificar si el cliente ya está reservado por OTRO cobrador diferente
            var activeReservation = await _customerRepository.GetActiveReservationAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (activeReservation != null && activeReservation.CollectorId != request.CollectorId)
            {
                return Result<ReserveCustomerResult>.Failure(
                    ResultErrorType.Conflict,
                    "Este cliente ya se encuentra reservado en ruta por otro cobrador."
                );
            }

            // 5. CASO PREVISUALIZACIÓN (confirm = false):
            // Devuelve las estimaciones y cálculos sin escribir en la base de datos
            if (!request.Confirm)
            {
                string kmString = (distance / 1000.0).ToString("F1");
                string previewMsg = $"Estás a {kmString} Km del cliente. El tiempo estimado de viaje es de {travelTimeMinutes} minutos. Si confirmas la ruta, el cliente quedará bloqueado exclusivamente para ti por {calculatedDuration} minutos.";

                var previewResult = new ReserveCustomerResult(
                    CustomerId: request.CustomerId,
                    DistanceInMeters: Math.Round(distance, 2),
                    EstimatedTravelTimeMinutes: travelTimeMinutes,
                    ReservationDurationMinutes: calculatedDuration,
                    RequiresConfirmation: true,
                    IsConfirmed: false,
                    ExpiresAt: null,
                    Message: previewMsg
                );

                return Result<ReserveCustomerResult>.Success(previewResult);
            }

            // 6. CASO CONFIRMACIÓN REAL (confirm = true):
            // Guarda la reserva en la base de datos o la extiende si es del mismo cobrador
            DateTime expiresAt;

            if (activeReservation != null)
            {
                // Es del mismo cobrador: Extender/refrescar la reserva
                activeReservation.Extend(calculatedDuration);
                expiresAt = activeReservation.ExpiresAt;
            }
            else
            {
                // Crear nueva reserva
                var newReservation = new CustomerReservation(
                    request.TenantId,
                    request.CustomerId,
                    request.CollectorId,
                    calculatedDuration
                );
                await _customerRepository.AddReservationAsync(newReservation, cancellationToken);
                expiresAt = newReservation.ExpiresAt;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var confirmResult = new ReserveCustomerResult(
                CustomerId: request.CustomerId,
                DistanceInMeters: Math.Round(distance, 2),
                EstimatedTravelTimeMinutes: travelTimeMinutes,
                ReservationDurationMinutes: calculatedDuration,
                RequiresConfirmation: false,
                IsConfirmed: true,
                ExpiresAt: expiresAt,
                Message: "Cliente reservado correctamente para el cobro en ruta."
            );

            return Result<ReserveCustomerResult>.Success(confirmResult);
        }

        /// <summary>
        /// Calcula la distancia geodésica entre dos puntos en metros usando la fórmula de Haversine.
        /// </summary>
        private static double CalculateDistanceInMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadius = 6371000; // radio en metros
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
