using FluentValidation;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public sealed class CreateLoanCommandValidator : AbstractValidator<CreateLoanCommand>
    {
        public CreateLoanCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage("El campo 'customerId' es obligatorio. Debe enviar el ID del cliente al que se le otorgará el préstamo.");

            RuleFor(x => x.CreatedByUserId)
                .NotEmpty()
                .WithMessage("No se pudo identificar al usuario autenticado. Por favor, inicie sesión nuevamente.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("El campo 'amount' es obligatorio y debe ser un valor mayor a cero.");

            RuleFor(x => x.LoanConfigId)
                .NotEmpty()
                .WithMessage("El campo 'loanConfigId' es obligatorio. Debe enviar el ID de la configuración de plazo e interés del préstamo.");

            RuleFor(x => x.FirstPaymentDate)
                .NotEmpty()
                .WithMessage("El campo 'firstPaymentDate' es obligatorio. Use el formato YYYY-MM-DD.")
                .Must(d => d != default)
                .WithMessage("La fecha en 'firstPaymentDate' no tiene un formato válido. Use YYYY-MM-DD (ej: 2026-07-10).");

            RuleFor(x => x.AdjustmentPosition)
                .Must(val => val == "first" || val == "last")
                .WithMessage("El campo 'adjustmentPosition' solo acepta los valores 'first' o 'last'. Valor recibido: '{PropertyValue}'.");
        }
    }
}
