using MediatR;
using System;
using LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed record LoginApkCommand(
        string Credential,
        Guid InstallationId,
        string? DeviceName,
        string? DeviceModel,
        AppPlatform? Platform,
        string? AppVersion,
        int? AppBuildNumber
    ) : IRequest<Result<LoginApkResult>>;
}
