using System;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.RequestApkBuild
{
    public sealed record RequestApkBuildResult(
        Guid BuildId,
        string Status,
        string Message
    );
}
