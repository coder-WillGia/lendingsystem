using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.CompleteApkBuild
{
    public sealed class CompleteApkBuildHandler : IRequestHandler<CompleteApkBuildCommand, Result<bool>>
    {
        private readonly IApkBuildRepository _apkBuildRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CompleteApkBuildHandler(
            IApkBuildRepository apkBuildRepository,
            IUnitOfWork unitOfWork)
        {
            _apkBuildRepository = apkBuildRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(CompleteApkBuildCommand request, CancellationToken cancellationToken)
        {
            // 1. Buscar la compilación pendiente activa para este cobrador
            var build = await _apkBuildRepository.GetActiveByCollectorIdAsync(request.CollectorId, cancellationToken);
            if (build == null)
            {
                return Result<bool>.Failure(ResultErrorType.NotFound, "No se encontró ninguna solicitud de compilación pendiente para este cobrador.");
            }

            // 2. Actualizar el estado de compilación según la notificación del webhook
            if (request.Status == "Completed")
            {
                build.Complete(request.SecureUrl, request.PublicId);
            }
            else
            {
                build.Fail();
            }

            _apkBuildRepository.Update(build);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
