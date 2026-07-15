using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Payments.Domain.Entities;
using LendingSystem.Core.Modules.Payments.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Enums;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

using LendingSystem.Core.Modules.Customers.Application.Ports;

namespace LendingSystem.Core.Modules.Payments.Application.ProcessPayment
{
    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICollectorRepository _collectorRepository;
        private readonly ICashMovementRepository _cashMovementRepository;
        private readonly IReverseGeocodingService _geocodingService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantProvider _tenantProvider;

        public ProcessPaymentCommandHandler(
            ILoanRepository loanRepository,
            IPaymentRepository paymentRepository,
            ICollectorRepository collectorRepository,
            ICashMovementRepository cashMovementRepository,
            IReverseGeocodingService geocodingService,
            ICustomerRepository customerRepository,
            IUnitOfWork unitOfWork,
            ITenantProvider tenantProvider)
        {
            _loanRepository = loanRepository;
            _paymentRepository = paymentRepository;
            _collectorRepository = collectorRepository;
            _cashMovementRepository = cashMovementRepository;
            _geocodingService = geocodingService;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _tenantProvider = tenantProvider;
        }

        public async Task Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantProvider.GetTenantId();
            if (tenantId == null || tenantId == Guid.Empty)
            {
                throw new InvalidOperationException("Se requiere un contexto de empresa (tenant) activo.");
            }

            var loan = await _loanRepository.GetByIdAsync(request.LoanId, cancellationToken);
            if (loan == null)
            {
                throw new InvalidOperationException("El préstamo especificado no existe.");
            }

            // Validar tenant del préstamo
            if (loan.TenantId != tenantId.Value)
            {
                throw new InvalidOperationException("El préstamo no pertenece a esta empresa (tenant).");
            }

            if (loan.OutstandingBalance.Amount <= 0)
            {
                throw new InvalidOperationException("El préstamo ya se encuentra completamente pagado.");
            }

            // 1. Obtener la cuota que se desea pagar
            var targetInstallment = loan.Installments
                .FirstOrDefault(i => i.InstallmentNumber == request.InstallmentNumber);
            if (targetInstallment == null)
            {
                throw new InvalidOperationException($"No se encontró la cuota número {request.InstallmentNumber} para este préstamo.");
            }

            if (targetInstallment.Status == InstallmentStatus.Paid)
            {
                throw new InvalidOperationException($"La cuota número {request.InstallmentNumber} ya ha sido pagada.");
            }

            // 2. Validar que no existan cuotas anteriores pendientes
            var hasPendingPrevious = loan.Installments
                .Any(i => i.InstallmentNumber < request.InstallmentNumber && i.Status != InstallmentStatus.Paid);
            if (hasPendingPrevious)
            {
                throw new InvalidOperationException($"No se puede pagar la cuota {request.InstallmentNumber} porque existen cuotas anteriores pendientes de pago.");
            }

            // El monto a pagar es exactamente el monto total de la cuota (Todo o Nada)
            decimal amountToPay = targetInstallment.Amount.Amount;

            // Resolver el CollectorId a utilizar
            Guid resolvedCollectorId;
            bool isOfficeBox = false;

            if (request.CollectorId.HasValue && request.CollectorId.Value != Guid.Empty)
            {
                // Caso Cobrador (APK)
                var collector = await _collectorRepository.GetByIdAsync(request.CollectorId.Value, cancellationToken);
                if (collector == null)
                {
                    throw new InvalidOperationException("El cobrador especificado no existe o ha sido eliminado.");
                }

                // Validar tenant del cobrador
                if (collector.TenantId != tenantId.Value)
                {
                    throw new InvalidOperationException("El cobrador no pertenece a esta empresa (tenant).");
                }

                resolvedCollectorId = request.CollectorId.Value;
                isOfficeBox = collector.IsOfficeBox;
            }
            else
            {
                // Caso Administrador (Web): Resolver automáticamente la Caja Oficina ("Oficina Central")
                var officeCollector = await _collectorRepository.GetOfficeBoxByTenantIdAsync(tenantId.Value, cancellationToken);
                if (officeCollector == null)
                {
                    throw new InvalidOperationException("No se encontró la Caja Oficina Central (caja administrativa) para esta empresa.");
                }

                resolvedCollectorId = officeCollector.Id;
                isOfficeBox = true;
            }

            // --- VALIDACIÓN DE COBRO EN RUTA Y DISTANCIA (< 100 METROS) ---
            if (!isOfficeBox)
            {
                // 1. Verificar si el cobrador tiene una reserva de ruta activa para este cliente
                var routeReservation = await _customerRepository.GetActiveReservationForCollectorAsync(tenantId.Value, resolvedCollectorId, cancellationToken);
                if (routeReservation == null || routeReservation.CustomerId != loan.CustomerId)
                {
                    throw new InvalidOperationException("No tienes una ruta activa vigente registrada para este cliente. Debes iniciar la ruta desde Clientes Cercanos antes de poder realizar el cobro.");
                }

                // 2. Verificar la distancia entre las coordenadas de cobro y el domicilio del cliente (solo si no tiene exención de cobro remoto)
                if (!routeReservation.AllowRemotePayment)
                {
                    var customer = await _customerRepository.GetByIdAsync(tenantId.Value, loan.CustomerId, cancellationToken);
                    if (customer != null && customer.Location != null)
                    {
                        double distance = CalculateDistanceInMeters(
                            request.Latitude,
                            request.Longitude,
                            customer.Location.Latitude,
                            customer.Location.Longitude
                        );

                        if (distance > 100.0)
                        {
                            throw new InvalidOperationException($"No puedes registrar el cobro. Estás demasiado lejos del domicilio registrado del cliente ({Math.Round(distance)} metros). Debes estar a menos de 100 metros para cobrar.");
                        }
                    }
                }
            }

            // Registrar pago en el préstamo (amortización)
            loan.RegisterPayment(amountToPay, DateTime.UtcNow);

            // Obtener dirección y ubicación
            string? collectionAddress;
            Location location;

            if (isOfficeBox)
            {
                collectionAddress = "Oficina Central";
                location = new Location(0.0, 0.0);
            }
            else
            {
                // Obtener dirección resolviendo coordenadas de geocoding inverso
                collectionAddress = await _geocodingService.GetAddressFromCoordinatesAsync(request.Latitude, request.Longitude, cancellationToken);
                location = new Location(request.Latitude, request.Longitude);
            }

            var payment = new Payment(
                tenantId.Value,
                request.LoanId,
                resolvedCollectorId,
                amountToPay,
                location,
                collectionAddress,
                request.Notes,
                createdByUserId: request.CurrentUserId // Auditoría completa
            );

            var cashMovement = new CashMovement(
                tenantId.Value,
                resolvedCollectorId,
                CashMovementType.Inflow,
                amountToPay,
                $"Collection of installment {request.InstallmentNumber} - Loan ID: {loan.Id}",
                authorizedById: request.CurrentUserId // Corregido: apunta a users.id
            );

            await _paymentRepository.AddAsync(payment, cancellationToken);
            await _cashMovementRepository.AddAsync(cashMovement, cancellationToken);

            _loanRepository.Update(loan);

            // Clean up any active customer route reservation upon payment completion
            var activeReservation = await _customerRepository.GetActiveReservationAsync(tenantId.Value, loan.CustomerId, cancellationToken);
            if (activeReservation != null)
            {
                _customerRepository.DeleteReservation(activeReservation);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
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