using FluentValidation;

namespace LendingSystem.Core.Modules.Users.Application.CreatePlatformUser
{
    public sealed class CreatePlatformUserValidator : AbstractValidator<CreatePlatformUserCommand>
    {
        public CreatePlatformUserValidator()
        {
            RuleFor(x => x.TenantId)
                .NotEmpty().WithMessage("El ID de la empresa es obligatorio.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre completo no puede superar los 150 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("Se requiere una dirección de correo electrónico válida.")
                .MaximumLength(150).WithMessage("El correo electrónico no puede superar los 150 caracteres.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("El ID del rol es obligatorio.");
        }
    }
}
