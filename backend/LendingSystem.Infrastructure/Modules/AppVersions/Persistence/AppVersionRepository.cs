using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.AppVersions.Domain.Entities;
using LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects;
using LendingSystem.Core.Modules.AppVersions.Application.Ports;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.AppVersions.Persistence
{
    public sealed class AppVersionRepository : IAppVersionRepository
    {
        private readonly ApplicationDbContext _context;

        public AppVersionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AppVersion appVersion, CancellationToken ct)
        {
            await _context.Set<AppVersion>().AddAsync(appVersion, ct);
        }

        public async Task<AppVersion?> GetLatestActiveVersionAsync(AppPlatform platform, CancellationToken ct)
        {
            return await _context.Set<AppVersion>()
                .Where(v => v.Platform == platform && v.IsActive && v.PublishedAt != null)
                .OrderByDescending(v => v.BuildNumber)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<AppVersion?> GetByPlatformAndBuildNumberAsync(AppPlatform platform, int buildNumber, CancellationToken ct)
        {
            return await _context.Set<AppVersion>()
                .FirstOrDefaultAsync(v => v.Platform == platform && v.BuildNumber == buildNumber, ct);
        }

        public async Task<IEnumerable<AppVersion>> ListActiveByPlatformAsync(AppPlatform platform, CancellationToken ct)
        {
            return await _context.Set<AppVersion>()
                .Where(v => v.Platform == platform && v.IsActive)
                .OrderByDescending(v => v.BuildNumber)
                .ToListAsync(ct);
        }
    }
}
