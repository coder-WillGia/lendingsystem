using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Customers.Domain.Services;
using LendingSystem.Core.Modules.Customers.Domain.ValueObjects;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.UpdateCustomer
{
    public sealed class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, Result<UpdateCustomerResult>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly CustomerDomainService _customerDomainService;
        private readonly IReverseGeocodingService _geocodingService;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCustomerHandler(
            ICustomerRepository customerRepository, 
            CustomerDomainService customerDomainService,
            IReverseGeocodingService geocodingService,
            IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _customerDomainService = customerDomainService;
            _geocodingService = geocodingService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<UpdateCustomerResult>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener cliente existente
            var customer = await _customerRepository.GetByIdAsync(request.TenantId, request.CustomerId, cancellationToken);
            if (customer == null || customer.IsDeleted)
            {
                return Result<UpdateCustomerResult>.Failure(ResultErrorType.NotFound, "El cliente solicitado no existe.");
            }

            // 2. Validar que no se envíen datos vacíos (Todos los campos son obligatorios en edición)
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<UpdateCustomerResult>.Failure(ResultErrorType.ValidationError, "El nombre del cliente es obligatorio y no puede enviarse vacío.");
            }
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return Result<UpdateCustomerResult>.Failure(ResultErrorType.ValidationError, "El número de teléfono es obligatorio y no puede enviarse vacío.");
            }
            if (string.IsNullOrWhiteSpace(request.NationalId))
            {
                return Result<UpdateCustomerResult>.Failure(ResultErrorType.ValidationError, "El número de documento (DNI) es obligatorio y no puede enviarse vacío.");
            }

            // 3. Validar DNI único si cambió
            if (!string.Equals(customer.NationalId, request.NationalId, StringComparison.OrdinalIgnoreCase))
            {
                var isDniUnique = await _customerDomainService.IsNationalIdUniqueAsync(request.TenantId, request.NationalId, cancellationToken);
                if (!isDniUnique)
                {
                    return Result<UpdateCustomerResult>.Failure(ResultErrorType.Conflict, $"El documento de identidad '{request.NationalId}' ya se encuentra registrado por otro cliente.");
                }
            }

            // 4. Validar Teléfono único si cambió
            if (!string.Equals(customer.PhoneNumber, request.PhoneNumber, StringComparison.OrdinalIgnoreCase))
            {
                var isPhoneUnique = await _customerDomainService.IsPhoneNumberUniqueAsync(request.TenantId, request.PhoneNumber, cancellationToken);
                if (!isPhoneUnique)
                {
                    return Result<UpdateCustomerResult>.Failure(ResultErrorType.Conflict, $"El número de teléfono '{request.PhoneNumber}' ya se encuentra registrado por otro cliente.");
                }
            }

            // 4. Resolver geocoding inverso para la dirección
            var address = customer.Address;
            var locationChanged = customer.Location == null 
                || Math.Abs(customer.Location.Latitude - request.Latitude) > 0.00001 
                || Math.Abs(customer.Location.Longitude - request.Longitude) > 0.00001;

            if (locationChanged)
            {
                address = await _geocodingService.GetAddressFromCoordinatesAsync(request.Latitude, request.Longitude, cancellationToken);
            }

            // 5. Actualizar información del cliente
            var location = new CustomerLocation(request.Latitude, request.Longitude);
            customer.UpdateInfo(
                request.Name,
                request.PhoneNumber,
                address,
                request.BusinessName,
                request.NationalId,
                location
            );

            // Manejar activación / desactivación
            if (request.IsActive && !customer.IsActive)
            {
                customer.Activate();
            }
            else if (!request.IsActive && customer.IsActive)
            {
                customer.Deactivate();
            }

            // 6. Guardar cambios en la base de datos
            _customerRepository.Update(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new UpdateCustomerResult(
                Id: customer.Id,
                Name: customer.Name,
                PhoneNumber: customer.PhoneNumber,
                Address: customer.Address,
                BusinessName: customer.BusinessName,
                NationalId: customer.NationalId,
                Latitude: customer.Location?.Latitude,
                Longitude: customer.Location?.Longitude,
                IsActive: customer.IsActive
            );

            return Result<UpdateCustomerResult>.Success(resultPayload);
        }
    }
}
