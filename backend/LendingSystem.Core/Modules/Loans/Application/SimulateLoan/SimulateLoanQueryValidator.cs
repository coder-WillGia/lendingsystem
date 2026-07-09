using FluentValidation;

namespace LendingSystem.Core.Modules.Loans.Application.SimulateLoan
{
    public sealed class SimulateLoanQueryValidator : AbstractValidator<SimulateLoanQuery>
    {
        public SimulateLoanQueryValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("El campo 'amount' es obligatorio y debe ser un valor mayor a cero.");

            RuleFor(x => x.FirstPaymentDate)
                .NotEmpty()
                .WithMessage("El campo 'firstPaymentDate' es obligatorio. Use el formato YYYY-MM-DD.")
                .Must(d => d != default)
                .WithMessage("La fecha en 'firstPaymentDate' no tiene un formato válido. Use YYYY-MM-DD (ej: 2026-07-10).");

            RuleFor(x => x.AdjustmentPosition)
                .Must(val => val == "first" || val == "last")
                .WithMessage("El campo 'adjustmentPosition' solo acepta los valores 'first' o 'last'. Valor recibido: '{PropertyValue}'.");

            RuleFor(x => x.Page)
                .GreaterThan(0)
                .WithMessage("El campo 'page' debe ser un número entero mayor a cero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("El campo 'pageSize' debe estar entre 1 y 100. No se permite solicitar más de 100 registros por página.");
        }
    }
}
