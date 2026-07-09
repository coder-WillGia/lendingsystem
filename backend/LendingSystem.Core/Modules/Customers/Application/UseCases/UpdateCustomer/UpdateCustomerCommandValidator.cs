using FluentValidation;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.UpdateCustomer
{
    public sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerCommandValidator()
        {
            RuleFor(x => x.TenantId)
                .NotEmpty().WithMessage("El ID del Tenant no es válido.");

            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("El ID del cliente es obligatorio.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("El número de teléfono es obligatorio.")
                .MaximumLength(20).WithMessage("El teléfono no puede superar los 20 caracteres.");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("El número de documento (DNI/RUC) es obligatorio.")
                .MaximumLength(20).WithMessage("El documento de identidad no puede superar los 20 caracteres.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90.0, 90.0).WithMessage("La latitud debe estar entre -90 y 90 grados.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180.0, 180.0).WithMessage("La longitud debe estar entre -180 y 180 grados.");
        }
    }
}
