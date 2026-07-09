using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Entities;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Enums;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.ApkBuilds
{
    public sealed class ApkBuildRepository : IApkBuildRepository
    {
        private readonly ApplicationDbContext _context;

        public ApkBuildRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ApkBuild apkBuild, CancellationToken ct)
        {
            await _context.ApkBuilds.AddAsync(apkBuild, ct);
        }

        public async Task<ApkBuild?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            // Ignoramos los query filters para permitir descargas globales o consultas cruzadas
            return await _context.ApkBuilds
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<ApkBuild?> GetActiveByCollectorIdAsync(Guid collectorId, CancellationToken ct)
        {
            // Retorna la solicitud más reciente que se encuentre pendiente (Pending)
            return await _context.ApkBuilds
                .IgnoreQueryFilters()
                .Where(x => x.CollectorId == collectorId && x.Status == ApkBuildStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<IEnumerable<ApkBuild>> GetHistoryByCollectorIdAsync(Guid collectorId, CancellationToken ct)
        {
            // Retorna todas las compilaciones asociadas al cobrador ordenadas por creación descendente
            return await _context.ApkBuilds
                .IgnoreQueryFilters()
                .Where(x => x.CollectorId == collectorId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);
        }

        public void Update(ApkBuild apkBuild)
        {
            _context.ApkBuilds.Update(apkBuild);
        }
    }
}

