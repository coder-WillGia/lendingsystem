using System;
using System.Collections.Generic;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed record LoginApkResult(
        string AccessToken,
        DateTime ExpiresAt,
        string FullName,
        string Email,
        string Role,
        IEnumerable<string> Permissions
    );
}
