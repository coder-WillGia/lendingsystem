using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.Collectors.Application.Ports;
using LendingSystem.Core.Modules.Shared.Application.Ports;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkBuildHistory
{
    /// <summary>
    /// Manejador para obtener el historial paginado de compilaciones de APK de un cobrador.
    /// </summary>
    public sealed class GetApkBuildHistoryQueryHandler : IRequestHandler<GetApkBuildHistoryQuery, Result<PagedResult<ApkBuildHistoryItemDto>>>
    {
        private readonly IApkBuildRepository _apkBuildRepository;
        private readonly ICollectorRepository _collectorRepository;

        /// <summary>
        /// Inicializa una nueva instancia de GetApkBuildHistoryQueryHandler inyectando los repositorios necesarios.
        /// </summary>
        public GetApkBuildHistoryQueryHandler(
            IApkBuildRepository apkBuildRepository,
            ICollectorRepository collectorRepository)
        {
            _apkBuildRepository = apkBuildRepository;
            _collectorRepository = collectorRepository;
        }

        /// <summary>
        /// Procesa la consulta, valida la existencia del cobrador, pagina los resultados y los formatea.
        /// </summary>
        public async Task<Result<PagedResult<ApkBuildHistoryItemDto>>> Handle(GetApkBuildHistoryQuery request, CancellationToken cancellationToken)
        {
            // 1. Validar que el cobrador exista y pertenezca al Tenant del administrador autenticado
            var collector = await _collectorRepository.GetByIdAndTenantIdAsync(request.TenantId, request.CollectorId, cancellationToken);
            if (collector == null)
            {
                return Result<PagedResult<ApkBuildHistoryItemDto>>.Failure(
                    ResultErrorType.NotFound, "El cobrador especificado no existe o no pertenece a este tenant.");
            }


            // 2. Obtener todas las compilaciones del cobrador ordenadas por creación descendente
            var allBuilds = await _apkBuildRepository.GetHistoryByCollectorIdAsync(request.CollectorId, cancellationToken);
            var buildList = allBuilds.ToList();

            int totalCount = buildList.Count;

            // 3. Aplicar paginación en memoria
            var pagedBuilds = buildList
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(build =>
                {
                    bool isExpired = build.ExpiresAt.HasValue && build.ExpiresAt.Value <= DateTime.UtcNow;
                    string statusString = build.Status.ToString();

                    // Ajustar estado dinámicamente si ya expiró pero en la DB no está actualizado
                    if (build.Status == Domain.Enums.ApkBuildStatus.Completed && isExpired)
                    {
                        statusString = Domain.Enums.ApkBuildStatus.Expired.ToString();
                    }

                    return new ApkBuildHistoryItemDto(
                        build.Id,
                        statusString,
                        build.CreatedAt,
                        build.ExpiresAt,
                        isExpired
                    );
                })
                .ToList();

            // 4. Crear el resultado paginado estructurado
            var pagedResult = PagedResult<ApkBuildHistoryItemDto>.Create(
                pagedBuilds,
                totalCount,
                request.PageNumber,
                request.PageSize
            );

            return Result<PagedResult<ApkBuildHistoryItemDto>>.Success(pagedResult);
        }
    }
}
