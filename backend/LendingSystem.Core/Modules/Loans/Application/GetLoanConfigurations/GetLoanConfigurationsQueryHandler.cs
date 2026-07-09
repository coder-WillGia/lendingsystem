using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations
{
    public sealed class GetLoanConfigurationsQueryHandler : IRequestHandler<GetLoanConfigurationsQuery, List<LoanConfigurationDto>>
    {
        private readonly ILoanConfigurationRepository _repository;

        public GetLoanConfigurationsQueryHandler(ILoanConfigurationRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<LoanConfigurationDto>> Handle(GetLoanConfigurationsQuery request, CancellationToken cancellationToken)
        {
            var configs = await _repository.ListActiveAsync(cancellationToken);

            return configs.Select(c => new LoanConfigurationDto(
                Id: c.Id,
                TermInDays: c.TermInDays,
                InterestRate: c.InterestRate,
                IsActive: c.IsActive
            )).ToList();
        }
    }
}
