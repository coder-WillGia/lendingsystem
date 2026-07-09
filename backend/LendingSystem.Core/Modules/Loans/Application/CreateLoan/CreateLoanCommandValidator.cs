using FluentValidation;
using System;

namespace LendingSystem.Core.Modules.Loans.Application.CreateLoan
{
    public sealed class CreateLoanCommandValidator : AbstractValidator<CreateLoanCommand>
    {
        public CreateLoanCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("El ID del cliente (CustomerId) es obligatorio.");

            RuleFor(x => x.CreatedByUserId)
                .NotEmpty().WithMessage("El ID del usuario creador (CreatedByUserId) es obligatorio.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("El monto del préstamo (Amount) debe ser mayor a cero.");

            RuleFor(x => x.LoanConfigId)
                .NotEmpty().WithMessage("El ID de la configuración de préstamo (LoanConfigId) es obligatorio.");

            RuleFor(x => x.FirstPaymentDate)
                .NotEmpty().WithMessage("La fecha del primer pago (FirstPaymentDate) es obligatoria.");
        }
    }
}
