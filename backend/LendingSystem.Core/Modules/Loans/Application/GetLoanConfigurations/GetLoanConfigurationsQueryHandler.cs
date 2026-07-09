using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Loans.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Loans.Application.GetLoanConfigurations
{
    public sealed class GetLoanConfigurationsQueryHandler : IRequestHandler<GetLoanConfigurationsQuery, PagedResult<LoanConfigurationDto>>
    {
        private readonly ILoanConfigurationRepository _repository;

        public GetLoanConfigurationsQueryHandler(ILoanConfigurationRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<LoanConfigurationDto>> Handle(GetLoanConfigurationsQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (configs, totalCount) = await _repository.ListActivePagedAsync(page, pageSize, cancellationToken);

            var dtos = configs.Select(c => new LoanConfigurationDto(
                Id: c.Id,
                TermInDays: c.TermInDays,
                InterestRate: c.InterestRate,
                IsActive: c.IsActive
            )).ToList();

            return PagedResult<LoanConfigurationDto>.Create(dtos, totalCount, page, pageSize);
        }
    }
}
