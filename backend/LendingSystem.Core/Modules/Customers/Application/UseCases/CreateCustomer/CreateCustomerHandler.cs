using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Customers.Domain.ValueObjects;
using LendingSystem.Core.Modules.Customers.Domain.Services;
using LendingSystem.Core.Modules.Customers.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.CreateCustomer
{
    public sealed class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Result<CreateCustomerResult>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly CustomerDomainService _customerDomainService;

        public CreateCustomerHandler(
            ICustomerRepository customerRepository, 
            CustomerDomainService customerDomainService)
        {
            _customerRepository = customerRepository;
            _customerDomainService = customerDomainService;
        }

        public async Task<Result<CreateCustomerResult>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar que el tenantId sea válido
            if (request.TenantId == Guid.Empty)
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El ID del Tenant no es válido.");
            }

            // 2. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El nombre del cliente es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El número de teléfono es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(request.Address))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "La dirección es obligatoria.");
            }
            if (string.IsNullOrWhiteSpace(request.NationalId))
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, "El número de documento (DNI/RUC) es obligatorio.");
            }

            // 3. Validar regla de negocio de DNI único usando el Domain Service
            var isUnique = await _customerDomainService.IsNationalIdUniqueAsync(request.TenantId, request.NationalId, cancellationToken);
            if (!isUnique)
            {
                return Result<CreateCustomerResult>.Failure(ResultErrorType.Conflict, $"El cliente con documento '{request.NationalId}' ya está registrado en esta empresa.");
            }

            // 4. Construir Location si se envían coordenadas
            CustomerLocation? location = null;
            if (request.Latitude.HasValue && request.Longitude.HasValue)
            {
                try
                {
                    location = new CustomerLocation(request.Latitude.Value, request.Longitude.Value);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    return Result<CreateCustomerResult>.Failure(ResultErrorType.ValidationError, ex.Message);
                }
            }

            // 5. Crear entidad Customer
            var customer = new Customer(
                tenantId: request.TenantId,
                name: request.Name,
                phoneNumber: request.PhoneNumber,
                address: request.Address,
                businessName: request.BusinessName,
                nationalId: request.NationalId,
                location: location
            );

            // 6. Guardar en la base de datos
            await _customerRepository.AddAsync(customer, cancellationToken);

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
