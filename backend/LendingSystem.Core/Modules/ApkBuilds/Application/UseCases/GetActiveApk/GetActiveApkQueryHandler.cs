using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Application.Ports;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetActiveApk
{
    /// <summary>
    /// Manejador de la consulta para obtener la APK activa y vigente de un cobrador.
    /// </summary>
    public sealed class GetActiveApkQueryHandler : IRequestHandler<GetActiveApkQuery, Result<ActiveApkDto?>>
    {
        private readonly IApkBuildRepository _apkBuildRepository;
        private readonly ICollectorRepository _collectorRepository;

        /// <summary>
        /// Inicializa una nueva instancia de GetActiveApkQueryHandler inyectando los repositorios necesarios.
        /// </summary>
        public GetActiveApkQueryHandler(
            IApkBuildRepository apkBuildRepository,
            ICollectorRepository collectorRepository)
        {
            _apkBuildRepository = apkBuildRepository;
            _collectorRepository = collectorRepository;
        }

        /// <summary>
        /// Procesa la consulta para validar existencia del cobrador, verificar el estado y calcular la URL de descarga.
        /// </summary>
        public async Task<Result<ActiveApkDto?>> Handle(GetActiveApkQuery request, CancellationToken cancellationToken)
        {
            // 1. Validar que el cobrador exista y pertenezca al Tenant del administrador autenticado
            var collector = await _collectorRepository.GetByIdAndTenantIdAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<ActiveApkDto?>.Failure(
                    ResultErrorType.NotFound, "El cobrador especificado no existe o no pertenece a este tenant.");
            }


            // 2. Obtener el historial de compilaciones de APK del cobrador (ordenados por fecha descendente en BD)
            var builds = await _apkBuildRepository.GetHistoryByCollectorIdAsync(request.CollectorId, cancellationToken);
            var activeBuild = builds.FirstOrDefault();

            // Si nunca se ha solicitado ninguna compilación de APK para este cobrador
            if (activeBuild == null)
            {
                return Result<ActiveApkDto?>.Success(null);
            }

            // 3. Determinar si el link sigue vigente
            bool isExpired = activeBuild.ExpiresAt.HasValue && activeBuild.ExpiresAt.Value <= DateTime.UtcNow;
            string statusString = activeBuild.Status.ToString();

            // Si el estado es Completed pero ya pasó su hora de expiración, dinámicamente se presenta como Expired
            if (activeBuild.Status == Domain.Enums.ApkBuildStatus.Completed && isExpired)
            {
                statusString = Domain.Enums.ApkBuildStatus.Expired.ToString();
            }

            // 4. Calcular el enlace de descarga local
            // Solo se expone si está Completada y NO ha expirado
            string? downloadUrl = null;
            if (activeBuild.Status == Domain.Enums.ApkBuildStatus.Completed && !isExpired)
            {
                downloadUrl = $"/api/v1/tenant/collectors/download-apk/{activeBuild.Id}";
            }

            var dto = new ActiveApkDto(
                activeBuild.Id,
                statusString,
                activeBuild.CreatedAt,
                activeBuild.ExpiresAt,
                downloadUrl
            );

            return Result<ActiveApkDto?>.Success(dto);
        }
    }
}
