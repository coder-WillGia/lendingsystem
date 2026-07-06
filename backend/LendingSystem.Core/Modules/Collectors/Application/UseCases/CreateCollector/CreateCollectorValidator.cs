using FluentValidation;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed class CreateCollectorValidator : AbstractValidator<CreateCollectorCommand>
    {
        public CreateCollectorValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("Se requiere una dirección de correo electrónico válida.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("El número de teléfono es obligatorio.");
        }
    }
}
