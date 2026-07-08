using FluentValidation;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.CreateCustomer
{
    public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
                .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("El número de teléfono celular es obligatorio.")
                .Matches(@"^9\d{8}$").WithMessage("El teléfono celular debe ser un número válido de Perú (9 dígitos, comenzando con 9).");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("El número de documento de identidad (DNI) es obligatorio.")
                .Matches(@"^\d{8}$").WithMessage("El DNI de Perú debe tener exactamente 8 dígitos numéricos.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90.0, 90.0).WithMessage("La latitud debe estar dentro de los límites válidos (-90 a 90 grados).");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180.0, 180.0).WithMessage("La longitud debe estar dentro de los límites válidos (-180 a 180 grados).");
        }
    }
}
