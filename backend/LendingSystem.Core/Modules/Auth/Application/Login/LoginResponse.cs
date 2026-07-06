using System;

namespace LendingSystem.Core.Modules.Auth.Application.Login
{
    public sealed record LoginResponse(
        string Token,
        string FullName,
        string Email,
        Guid UserId,
        Guid? TenantId,
        string Role,
        string DefaultLandingRoute,
        DateTime ExpiresAt
    );
}
