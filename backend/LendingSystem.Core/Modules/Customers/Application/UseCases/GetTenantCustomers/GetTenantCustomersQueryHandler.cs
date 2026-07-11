using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using MediatR;

using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetTenantCustomers
{
    public sealed class GetTenantCustomersQueryHandler : IRequestHandler<GetTenantCustomersQuery, PagedResult<CustomerListItemDto>>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetTenantCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<PagedResult<CustomerListItemDto>> Handle(GetTenantCustomersQuery request, CancellationToken cancellationToken)
        {
            // Validar parámetros mínimos de paginación
            int page = request.Page <= 0 ? 1 : request.Page;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (customers, totalCount) = await _customerRepository.ListByTenantPagedAsync(request.TenantId, page, pageSize, cancellationToken);
            
            var dtos = customers.Select(c => new CustomerListItemDto(
                c.Id,
                c.Name,
                c.PhoneNumber,
                c.IsActive,
                c.NationalId
            )).ToList();

            return PagedResult<CustomerListItemDto>.Create(dtos, totalCount, page, pageSize);
        }
    }
}
