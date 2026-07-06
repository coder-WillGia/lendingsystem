using System;
using System.Collections.Generic;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed record LoginApkResult(
        string AccessToken,
        string RefreshToken,
        DateTime ExpiresAt,
        CollectorLoginDto Collector,
        IEnumerable<string> Permissions,
        AppVersionDto App
    );

    public sealed record CollectorLoginDto(
        Guid Id,
        string FullName,
        string Email,
        Guid TenantId,
        string Role
    );

    public sealed record AppVersionDto(
        bool UpdateRequired,
        string LatestVersion,
        string? DownloadUrl
    );
}
