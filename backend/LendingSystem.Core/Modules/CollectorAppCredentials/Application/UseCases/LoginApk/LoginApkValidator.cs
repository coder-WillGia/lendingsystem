using FluentValidation;
using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed class LoginApkValidator : AbstractValidator<LoginApkCommand>
    {
        public LoginApkValidator()
        {
            RuleFor(x => x.Credential)
                .NotEmpty().WithMessage("La credencial de la APK es obligatoria y no puede estar vacía.");

            RuleFor(x => x.InstallationId)
                .NotEmpty().WithMessage("El identificador de instalación (InstallationId) es obligatorio.")
                .NotEqual(Guid.Empty).WithMessage("El identificador de instalación no puede ser vacío (Guid.Empty).");

            RuleFor(x => x.DeviceName)
                .NotEmpty().WithMessage("El nombre del dispositivo (DeviceName) es obligatorio.");

            RuleFor(x => x.DeviceModel)
                .NotEmpty().WithMessage("El modelo del dispositivo (DeviceModel) es obligatorio.");

            RuleFor(x => x.Platform)
                .NotNull().WithMessage("La plataforma del dispositivo (Platform) es obligatoria y debe ser Android o Ios.");

            RuleFor(x => x.AppVersion)
                .NotEmpty().WithMessage("La versión de la aplicación (AppVersion) es obligatoria.");

            RuleFor(x => x.AppBuildNumber)
                .NotNull().WithMessage("El número de compilación (AppBuildNumber) es obligatorio.")
                .GreaterThan(0).WithMessage("El número de compilación debe ser mayor a cero.");
        }
    }
}
