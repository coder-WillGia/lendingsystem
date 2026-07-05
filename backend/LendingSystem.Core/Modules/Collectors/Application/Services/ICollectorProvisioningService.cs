using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Collectors.Application.UseCases;
using LendingSystem.Core.Modules.Collectors.Application.UseCases.CreateCollector;

namespace LendingSystem.Core.Modules.Collectors.Application.Services
{
    public interface ICollectorProvisioningService
    {
        Task<Result<CreateCollectorResult>> ProvisionCollectorAsync(
            Guid tenantId,
            string fullName,
            string email,
            string phoneNumber,
            Guid? createdByUserId,
            CancellationToken ct
        );
    }
}
