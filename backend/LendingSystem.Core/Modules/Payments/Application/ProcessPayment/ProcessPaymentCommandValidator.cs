using FluentValidation;

namespace LendingSystem.Core.Modules.Payments.Application.ProcessPayment
{
    public sealed class ProcessPaymentCommandValidator : AbstractValidator<ProcessPaymentCommand>
    {
        public ProcessPaymentCommandValidator()
        {
            RuleFor(x => x.LoanId)
                .NotEmpty().WithMessage("El ID del préstamo (LoanId) es obligatorio.");

            RuleFor(x => x.CurrentUserId)
                .NotEmpty().WithMessage("El ID del usuario actual (CurrentUserId) es obligatorio.");

            RuleFor(x => x.InstallmentNumber)
                .GreaterThan(0).WithMessage("El número de cuota (InstallmentNumber) debe ser mayor a cero.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).WithMessage("La latitud debe estar entre -90 y 90 grados.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).WithMessage("La longitud debe estar entre -180 y 180 grados.");
        }
    }
}
