using FluentValidation;

namespace LendingSystem.Core.Modules.Auth.Application.CreateTenant
{
    public sealed class CreateTenantValidator : AbstractValidator<CreateTenantCommand>
    {
        public CreateTenantValidator()
        {
            RuleFor(x => x.TenantName)
                .NotEmpty().WithMessage("El nombre de la empresa es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre de la empresa no puede superar los 150 caracteres.");

            RuleFor(x => x.BusinessName)
                .NotEmpty().WithMessage("La razón social es obligatoria.")
                .MaximumLength(150).WithMessage("La razón social no puede superar los 150 caracteres.");

            RuleFor(x => x.Ruc)
                .NotEmpty().WithMessage("El RUC es obligatorio.")
                .Matches(@"^[0-9]{11}$").WithMessage("El RUC debe constar de exactamente 11 dígitos numéricos.")
                .Must(ruc => string.IsNullOrEmpty(ruc) || ruc.StartsWith("10") || ruc.StartsWith("15") || ruc.StartsWith("17") || ruc.StartsWith("20"))
                .WithMessage("El RUC no es válido en Perú. Debe comenzar con 10, 15, 17 o 20.");

            RuleFor(x => x.AdminFullName)
                .NotEmpty().WithMessage("El nombre completo del administrador es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre completo del administrador no puede superar los 150 caracteres.");

            RuleFor(x => x.AdminEmail)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("Se requiere una dirección de correo electrónico válida.")
                .MaximumLength(150).WithMessage("El correo electrónico no puede superar los 150 caracteres.");

            RuleFor(x => x.AdminPassword)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");
        }
    }
}
