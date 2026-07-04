using System;

namespace LendingSystem.Frontend.Models.Responses
{
    public sealed record LoginResponse(
        string Token,
        Guid UserId,
        string Role,
        DateTime Expiration
    );
}
