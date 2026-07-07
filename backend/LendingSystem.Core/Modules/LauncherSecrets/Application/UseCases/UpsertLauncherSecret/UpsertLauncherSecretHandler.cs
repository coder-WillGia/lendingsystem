using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.LauncherSecrets.Domain.Entities;
using LendingSystem.Core.Modules.LauncherSecrets.Application.Ports;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.UpsertLauncherSecret
{
    public sealed class UpsertLauncherSecretHandler : IRequestHandler<UpsertLauncherSecretCommand, Result<UpsertLauncherSecretResult>>
    {
        private readonly ISecretLauncherCodeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpsertLauncherSecretHandler(
            ISecretLauncherCodeRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<UpsertLauncherSecretResult>> Handle(UpsertLauncherSecretCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.LauncherCode))
            {
                return Result<UpsertLauncherSecretResult>.Failure(ResultErrorType.ValidationError, "El código secreto del Launcher no puede estar vacío.");
            }

            var secret = await _repository.GetByTenantIdAsync(request.TenantId, cancellationToken);
            if (secret == null)
            {
                // Crear nuevo código para el tenant
                secret = new SecretLauncherCode(
                    id: Guid.NewGuid(),
                    tenantId: request.TenantId,
                    launcherCode: request.LauncherCode,
                    isActive: true
                );
                _repository.Add(secret);
            }
            else
            {
                // Actualizar código existente
                secret.UpdateCode(request.LauncherCode);
                // Si estaba inactivo, lo activamos
                if (!secret.IsActive)
                {
                    secret.Activate();
                }
                _repository.Update(secret);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<UpsertLauncherSecretResult>.Success(new UpsertLauncherSecretResult(
                LauncherCode: secret.LauncherCode,
                IsActive: secret.IsActive
            ));
        }
    }
}
