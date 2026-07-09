using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations
{
    public sealed record GetLoanConfigurationsQuery(int Page, int PageSize) : IRequest<PagedResult<LoanConfigurationDto>>;
}
