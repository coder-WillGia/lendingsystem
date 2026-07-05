using MediatR;
using System;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed record LoginApkCommand(
        string Credential,
        Guid InstallationId,
        string? DeviceName
    ) : IRequest<Result<LoginApkResult>>;
}
