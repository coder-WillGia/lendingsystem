using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.LauncherSecrets.Domain.Entities;
using LendingSystem.Core.Modules.LauncherSecrets.Application.Ports;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.LauncherSecrets
{
    public sealed class SecretLauncherCodeRepository : ISecretLauncherCodeRepository
    {
        private readonly ApplicationDbContext _context;

        public SecretLauncherCodeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SecretLauncherCode?> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return await _context.Set<SecretLauncherCode>()
                .FirstOrDefaultAsync(s => s.TenantId == tenantId, cancellationToken);
        }

        public void Add(SecretLauncherCode secretLauncherCode)
        {
            _context.Set<SecretLauncherCode>().Add(secretLauncherCode);
        }

        public void Update(SecretLauncherCode secretLauncherCode)
        {
            _context.Set<SecretLauncherCode>().Update(secretLauncherCode);
        }
    }
}
