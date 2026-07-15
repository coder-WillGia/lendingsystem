using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Enums;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkDownloadUrl
{
    public sealed class GetApkDownloadUrlHandler : IRequestHandler<GetApkDownloadUrlQuery, Result<string>>
    {
        private readonly IApkBuildRepository _apkBuildRepository;

        public GetApkDownloadUrlHandler(IApkBuildRepository apkBuildRepository)
        {
            _apkBuildRepository = apkBuildRepository;
        }

        public async Task<Result<string>> Handle(GetApkDownloadUrlQuery request, CancellationToken cancellationToken)
        {
            // 1. Obtener la solicitud de compilación
            var build = await _apkBuildRepository.GetByIdAsync(request.BuildId, cancellationToken);
            if (build == null)
            {
                return Result<string>.Failure(ResultErrorType.NotFound, "La solicitud de compilación no existe.");
            }

            // 2. Validar estado de la compilación
            if (build.Status == ApkBuildStatus.Pending)
            {
                return Result<string>.Failure(ResultErrorType.ValidationError, "El APK aún se está compilando. Por favor espere.");
            }

            if (build.Status == ApkBuildStatus.Failed)
            {
                return Result<string>.Failure(ResultErrorType.ValidationError, "La compilación del APK falló. Genere una nueva solicitud.");
            }

            if (build.Status == ApkBuildStatus.Expired || (build.ExpiresAt.HasValue && build.ExpiresAt.Value < DateTime.UtcNow))
            {
                return Result<string>.Failure(ResultErrorType.Conflict, "El enlace de descarga ha expirado (Válido hasta las 11:00 PM del día de compilación).");
            }

            if (string.IsNullOrWhiteSpace(build.SecureUrl))
            {
                return Result<string>.Failure(ResultErrorType.ValidationError, "La URL del APK no está disponible.");
            }

            // Retornar la URL de descarga segura de Cloudinary
            return Result<string>.Success(build.SecureUrl);
        }
    }
}
