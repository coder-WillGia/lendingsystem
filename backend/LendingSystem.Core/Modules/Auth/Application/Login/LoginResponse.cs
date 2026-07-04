using System;
using System.Collections.Generic;

namespace LendingSystem.Core.Modules.Auth.Application.Login
{
    public sealed record RouteDto(string Path, string Name, bool IsLanding);

    public sealed record LoginResponse(
        string Token,
        string FullName,
        string Email,
        Guid UserId,
        Guid? TenantId,
        string Role,
        List<string> Permissions,
        string DefaultLandingRoute,
        List<RouteDto> Routes,
        DateTime ExpiresAt
    );
}
