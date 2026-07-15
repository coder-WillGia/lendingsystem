using System;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.RequestApkBuild
{
    public sealed record RequestApkBuildCommand(
        Guid TenantId,
        Guid CollectorId,
        Guid CreatedByUserId,
        string ApiUrl,
        bool Force = false
    ) : IRequest<Result<RequestApkBuildResult>>;
}
