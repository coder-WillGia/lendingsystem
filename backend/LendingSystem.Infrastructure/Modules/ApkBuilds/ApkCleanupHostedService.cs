using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Enums;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LendingSystem.Infrastructure.Modules.ApkBuilds
{
    public sealed class ApkCleanupHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ApkCleanupHostedService> _logger;

        public ApkCleanupHostedService(
            IServiceProvider serviceProvider,
            ILogger<ApkCleanupHostedService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ApkCleanupHostedService iniciado de forma exitosa.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanExpiredBuildsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ocurrió un error inesperado al procesar la limpieza de compilaciones expiradas.");
                }

                // Esperar 1 minuto antes del próximo ciclo de limpieza
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }

        private async Task CleanExpiredBuildsAsync(CancellationToken ct)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var storageService = scope.ServiceProvider.GetRequiredService<IApkStorageService>();

            var now = DateTime.UtcNow;

            // Buscar compilaciones completadas cuya fecha de expiración haya pasado y no estén expiradas aún
            var expiredBuilds = await context.ApkBuilds
                .IgnoreQueryFilters()
                .Where(x => x.Status == ApkBuildStatus.Completed && x.ExpiresAt.HasValue && x.ExpiresAt.Value < now)
                .ToListAsync(ct);

            if (expiredBuilds.Count == 0)
            {
                return;
            }

            _logger.LogInformation("Detectadas {Count} compilaciones APK expiradas para limpiar físicamente.", expiredBuilds.Count);

            foreach (var build in expiredBuilds)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(build.CloudinaryPublicId))
                    {
                        // 1. Eliminar físicamente del almacenamiento remoto (Cloudinary o GitHub)
                        bool destroySuccess = await storageService.DestroyRawResourceAsync(build.CloudinaryPublicId, ct);
                        if (!destroySuccess)
                        {
                            _logger.LogWarning("No se pudo eliminar el archivo '{PublicId}' del almacenamiento remoto, pero se marcará como Expirado para evitar reintentos infinitos.", build.CloudinaryPublicId);
                        }
                    }


                    // 2. Cambiar estado a Expired
                    build.Expire();
                    context.ApkBuilds.Update(build);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Fallo al limpiar la compilación expirada {BuildId}.", build.Id);
                }
            }

            // 3. Guardar cambios en base de datos
            await context.SaveChangesAsync(ct);
            _logger.LogInformation("Limpieza de compilaciones expiradas completada.");
        }
    }
}
