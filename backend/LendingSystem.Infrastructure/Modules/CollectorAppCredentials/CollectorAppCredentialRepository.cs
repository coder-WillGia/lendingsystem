using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.CollectorAppCredentials
{
    public sealed class CollectorAppCredentialRepository : ICollectorAppCredentialRepository
    {
        private readonly ApplicationDbContext _context;

        public CollectorAppCredentialRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(CollectorAppCredential credential, CancellationToken ct)
        {
            await _context.Set<CollectorAppCredential>().AddAsync(credential, ct);
        }

        public async Task<CollectorAppCredential?> GetActiveByCredentialHashAsync(string hash, CancellationToken ct)
        {
            return await _context.Set<CollectorAppCredential>()
                .FirstOrDefaultAsync(c => c.CredentialHash == hash && c.Status == CollectorAppCredentialStatus.Active && c.RevokedAt == null, ct);
        }

        public async Task<IEnumerable<CollectorAppCredential>> GetByCollectorIdAsync(Guid collectorId, CancellationToken ct)
        {
            return await _context.Set<CollectorAppCredential>()
                .Where(c => c.CollectorId == collectorId)
                .ToListAsync(ct);
        }

        public async Task<bool> ExistsActiveForCollectorAsync(Guid collectorId, CancellationToken ct)
        {
            return await _context.Set<CollectorAppCredential>()
                .AnyAsync(c => c.CollectorId == collectorId && c.Status == CollectorAppCredentialStatus.Active && c.RevokedAt == null, ct);
        }

        public async Task<Collector?> GetCollectorByIdAsync(Guid collectorId, CancellationToken ct)
        {
            return await _context.Set<Collector>()
                .FirstOrDefaultAsync(c => c.Id == collectorId && !c.IsDeleted && c.IsActive, ct);
        }

        public void Update(CollectorAppCredential credential)
        {
            _context.Set<CollectorAppCredential>().Update(credential);
        }
    }
}
