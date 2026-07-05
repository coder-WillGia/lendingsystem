using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.Collectors.Application.Services;

namespace LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector
{
    public sealed class CreateCollectorHandler : IRequestHandler<CreateCollectorCommand, Result<CreateCollectorResult>>
    {
        private readonly ICollectorProvisioningService _provisioningService;

        public CreateCollectorHandler(ICollectorProvisioningService provisioningService)
        {
            _provisioningService = provisioningService;
        }

        public async Task<Result<CreateCollectorResult>> Handle(CreateCollectorCommand request, CancellationToken cancellationToken)
        {
            return await _provisioningService.ProvisionCollectorAsync(
                request.TenantId,
                request.FullName,
                request.Email,
                request.PhoneNumber,
                request.CreatedByUserId,
                cancellationToken
            );
        }
    }
}
