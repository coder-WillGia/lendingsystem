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

            RuleFor(x => x.CreatedByCollectorId)
                .NotEmpty().WithMessage("El ID del cobrador (CreatedByCollectorId) es obligatorio.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("El monto del préstamo (Amount) debe ser mayor a cero.");

            RuleFor(x => x.LoanConfigId)
                .GreaterThan(0).WithMessage("El ID de la configuración de préstamo (LoanConfigId) es obligatorio y debe ser mayor a cero.");

            RuleFor(x => x.FirstPaymentDate)
                .NotEmpty().WithMessage("La fecha del primer pago (FirstPaymentDate) es obligatoria.")
                .Must(date => date >= DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("La fecha del primer pago no puede ser en el pasado.");

            RuleFor(x => x.LastPaymentDate)
                .NotEmpty().WithMessage("La fecha del último pago (LastPaymentDate) es obligatoria.")
                .GreaterThanOrEqualTo(x => x.FirstPaymentDate).WithMessage("La fecha del último pago debe ser mayor o igual a la fecha del primer pago.");
        }
    }
}
