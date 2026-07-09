using FluentValidation;

namespace LendingSystem.Core.Modules.Payments.Application.GetPaymentsHistory
{
    public sealed class GetPaymentsHistoryQueryValidator : AbstractValidator<GetPaymentsHistoryQuery>
    {
        public GetPaymentsHistoryQueryValidator()
        {
            RuleFor(x => x.TenantId)
                .NotEmpty()
                .WithMessage("El identificador de empresa (tenantId) es requerido.");

            RuleFor(x => x.Page)
                .GreaterThan(0)
                .WithMessage("El número de página (page) debe ser mayor a cero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("El tamaño de página (pageSize) debe estar entre 1 y 100.");
        }
    }
}
