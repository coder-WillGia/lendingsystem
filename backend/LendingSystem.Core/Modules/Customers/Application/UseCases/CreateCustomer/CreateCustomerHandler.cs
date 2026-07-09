using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Customers.Domain.ValueObjects;
using LendingSystem.Core.Modules.Customers.Domain.Services;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.CreateCustomer
{
    public sealed class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Result<CreateCustomerResult>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly CustomerDomainService _customerDomainService;
        private readonly IReverseGeocodingService _geocodingService;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCustomerHandler(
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

        public async Task<Result<CreateCustomerResult>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar que el tenantId sea válido
            if (request.TenantId == Guid.Empty)
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El ID del Tenant no es válido.");
            }

            // 2. Validar campos obligatorios (No se permiten datos vacíos)
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El nombre del cliente es obligatorio y no puede enviarse vacío.");
            }
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El número de teléfono es obligatorio y no puede enviarse vacío.");
            }
            if (string.IsNullOrWhiteSpace(request.NationalId))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El número de documento (DNI) es obligatorio y no puede enviarse vacío.");
            }

            // 3. Validar regla de negocio de documento único
            var isDniUnique = await _customerDomainService.IsNationalIdUniqueAsync(request.TenantId, request.NationalId, cancellationToken);
            if (!isDniUnique)
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.Conflict, $"El documento de identidad '{request.NationalId}' ya se encuentra registrado por otro cliente.");
            }

            // 4. Validar regla de negocio de teléfono único
            var isPhoneUnique = await _customerDomainService.IsPhoneNumberUniqueAsync(request.TenantId, request.PhoneNumber, cancellationToken);
            if (!isPhoneUnique)
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.Conflict, $"El número de teléfono '{request.PhoneNumber}' ya se encuentra registrado por otro cliente.");
            }

            // 5. Construir Location obligatoria
            CustomerLocation location;
            try
            {
                location = new CustomerLocation(request.Latitude, request.Longitude);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, ex.Message);
            }

            // 6. Obtener dirección resolviendo coordenadas de geocoding inverso
            var address = await _geocodingService.GetAddressFromCoordinatesAsync(request.Latitude, request.Longitude, cancellationToken);

            // 7. Crear entidad Customer
            var customer = new Customer(
                tenantId: request.TenantId,
                name: request.Name,
                phoneNumber: request.PhoneNumber,
                address: address,
                businessName: request.BusinessName,
                nationalId: request.NationalId,
                location: location
            );

            // 8. Guardar en la base de datos
            await _customerRepository.AddAsync(customer, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultPayload = new CreateCustomerResult(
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

            return Result<CreateCustomerResult>.Success(resultPayload);
        }
    }
}
