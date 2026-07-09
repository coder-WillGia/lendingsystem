using System;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.ApkBuilds.Application.Ports;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.GenerateCollectorAppCredential;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.RequestApkBuild
{
    public sealed class RequestApkBuildHandler : IRequestHandler<RequestApkBuildCommand, Result<RequestApkBuildResult>>
    {
        private readonly IMediator _mediator;
        private readonly IGitHubActionsService _gitHubActionsService;
        private readonly IApkBuildRepository _apkBuildRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RequestApkBuildHandler(
            IMediator mediator,
            IGitHubActionsService gitHubActionsService,
            IApkBuildRepository apkBuildRepository,
            IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _gitHubActionsService = gitHubActionsService;
            _apkBuildRepository = apkBuildRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<RequestApkBuildResult>> Handle(RequestApkBuildCommand request, CancellationToken cancellationToken)
        {
            // 1. Generar la nueva credencial móvil (esto invalida y rota las anteriores automáticamente)
            var credentialCommand = new GenerateCollectorAppCredentialCommand(
                request.TenantId,
                request.CollectorId,
                request.CreatedByUserId,
                "Rotación Automática para Generación de APK Embebida"
            );


            var credentialResult = await _mediator.Send(credentialCommand, cancellationToken);
            if (!credentialResult.IsSuccess || credentialResult.Value == null)
            {
                return Result<RequestApkBuildResult>.Failure(
                    ResultErrorType.ValidationError,
                    $"Error al generar la credencial del cobrador: {credentialResult.ErrorMessage}"
                );
            }

            var credentialText = credentialResult.Value.CredentialPlainText;

            // 2. Crear la solicitud de compilación (ApkBuild) con estado Pending
            var build = new ApkBuild(request.TenantId, request.CollectorId);

            // 3. Disparar el workflow de compilación remota en GitHub Actions
            bool triggerSuccess = await _gitHubActionsService.TriggerWorkflowAsync(
                collectorId: request.CollectorId.ToString(),
                credential: credentialText,
                apiUrl: request.ApiUrl,
                appVersion: "1.0.0",
                buildNumber: "45",
                ct: cancellationToken
            );

            if (!triggerSuccess)
            {
                build.Fail();
            }

            // 4. Guardar en base de datos
            await _apkBuildRepository.AddAsync(build, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Result<RequestApkBuildResult>.Success(new RequestApkBuildResult(
                BuildId: build.Id,
                Status: build.Status.ToString(),
                Message: triggerSuccess 
                    ? "Compilación de APK solicitada con éxito. El Build System ha sido activado." 
                    : "No se pudo iniciar el Build System. Por favor, revise las configuraciones de GitHub Actions."
            ));
        }
    }
}
