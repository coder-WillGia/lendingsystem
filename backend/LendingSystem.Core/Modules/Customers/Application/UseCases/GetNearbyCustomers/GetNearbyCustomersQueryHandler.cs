using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Core.Modules.Shared.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetNearbyCustomers
{
    public sealed class GetNearbyCustomersQueryHandler : IRequestHandler<GetNearbyCustomersQuery, PagedResult<NearbyCustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetNearbyCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<PagedResult<NearbyCustomerDto>> Handle(GetNearbyCustomersQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (details, totalCount) = await _customerRepository.GetNearbyCustomersWithActiveLoansAsync(
                request.TenantId,
                request.CurrentCollectorId,
                request.Latitude,
                request.Longitude,
                request.RadiusInMeters,
                page,
                pageSize,
                cancellationToken
            );

            var dtos = details.Select(d => new NearbyCustomerDto(
                d.CustomerId,
                d.FullName,
                d.NationalId,
                d.PhoneNumber,
                d.Address,
                d.Latitude,
                d.Longitude,
                d.DistanceInMeters,
                d.ActiveLoansCount,
                d.TotalOutstandingBalance,
                d.IsReservedByMe
            )).ToList();

            return PagedResult<NearbyCustomerDto>.Create(dtos, totalCount, page, pageSize);
        }
    }
}
