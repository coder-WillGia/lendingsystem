using System.Collections.Generic;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations
{
    public sealed record GetLoanConfigurationsQuery() : IRequest<List<LoanConfigurationDto>>;
}
