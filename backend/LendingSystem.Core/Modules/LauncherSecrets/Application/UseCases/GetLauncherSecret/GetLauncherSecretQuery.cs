using MediatR;
using System;
using LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.GetLauncherSecret
{
    public sealed record GetLauncherSecretQuery(
        Guid TenantId
    ) : IRequest<Result<GetLauncherSecretResult>>;
}
