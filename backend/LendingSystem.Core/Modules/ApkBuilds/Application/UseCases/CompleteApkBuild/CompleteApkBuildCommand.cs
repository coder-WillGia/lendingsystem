using System;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.CompleteApkBuild
{
    public sealed record CompleteApkBuildCommand(
        Guid CollectorId,
        string SecureUrl,
        string PublicId,
        string Status
    ) : IRequest<Result<bool>>;
}
