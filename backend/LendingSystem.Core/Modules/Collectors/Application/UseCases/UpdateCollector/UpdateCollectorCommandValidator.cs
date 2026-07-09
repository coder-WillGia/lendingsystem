using FluentValidation;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.UpdateCollector
{
    public sealed class UpdateCollectorCommandValidator : AbstractValidator<UpdateCollectorCommand>
    {
        public UpdateCollectorCommandValidator()
        {
            RuleFor(x => x.TenantId)
                .NotEmpty().WithMessage("El ID del Tenant no es válido.");

            RuleFor(x => x.CollectorId)
                .NotEmpty().WithMessage("El ID del cobrador es obligatorio.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("El nombre del cobrador es obligatorio y no puede estar vacío.")
                .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio y no puede estar vacío.")
                .EmailAddress().WithMessage("El formato del correo electrónico es inválido.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("El número de teléfono es obligatorio y no puede estar vacío.")
                .MaximumLength(20).WithMessage("El teléfono no puede superar los 20 caracteres.");
        }
    }
}
