using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.LauncherSecrets.Application.Ports;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.GetLauncherSecret
{
    public sealed class GetLauncherSecretHandler : IRequestHandler<GetLauncherSecretQuery, Result<GetLauncherSecretResult>>
    {
        private readonly ISecretLauncherCodeRepository _repository;

        public GetLauncherSecretHandler(ISecretLauncherCodeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<GetLauncherSecretResult>> Handle(GetLauncherSecretQuery request, CancellationToken cancellationToken)
        {
            var secret = await _repository.GetByTenantIdAsync(request.TenantId, cancellationToken);
            if (secret == null)
            {
                return Result<GetLauncherSecretResult>.Failure(ResultErrorType.NotFound, "No se ha configurado un código secreto para el Launcher en este Tenant.");
            }

            return Result<GetLauncherSecretResult>.Success(new GetLauncherSecretResult(secret.LauncherCode, secret.IsActive));
        }
    }
}
