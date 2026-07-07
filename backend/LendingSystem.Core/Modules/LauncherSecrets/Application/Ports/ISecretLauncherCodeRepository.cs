using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.LauncherSecrets.Domain.Entities;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.Ports
{
    public interface ISecretLauncherCodeRepository
    {
        Task<SecretLauncherCode?> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken);
        void Add(SecretLauncherCode secretLauncherCode);
        void Update(SecretLauncherCode secretLauncherCode);
    }
}
