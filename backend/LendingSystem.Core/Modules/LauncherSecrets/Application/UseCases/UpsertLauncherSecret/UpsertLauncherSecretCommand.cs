using MediatR;
using System;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.UpsertLauncherSecret
{
    public sealed record UpsertLauncherSecretCommand(
        Guid TenantId,
        string LauncherCode
    ) : IRequest<Result<UpsertLauncherSecretResult>>;
}
