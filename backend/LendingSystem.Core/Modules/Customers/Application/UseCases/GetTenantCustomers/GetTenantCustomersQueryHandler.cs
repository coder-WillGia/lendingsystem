using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using MediatR;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases.GetTenantCustomers
{
    public sealed class GetTenantCustomersQueryHandler : IRequestHandler<GetTenantCustomersQuery, List<CustomerListItemDto>>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetTenantCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<List<CustomerListItemDto>> Handle(GetTenantCustomersQuery request, CancellationToken cancellationToken)
        {
            var customers = await _customerRepository.ListByTenantAsync(request.TenantId, cancellationToken);
            
            return customers.Select(c => new CustomerListItemDto(
                c.Id,
                c.Name,
                c.PhoneNumber,
                c.IsActive
            )).ToList();
        }
    }
}
