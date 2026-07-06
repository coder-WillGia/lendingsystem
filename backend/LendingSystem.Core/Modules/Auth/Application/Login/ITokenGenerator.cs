using System;
using System.Collections.Generic;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Application.Login
{
    /// <summary>
    /// Hexagonal port: the Application layer depends on this interface,
    /// not on any JWT library. The Infrastructure layer provides the implementation.
    /// </summary>
    public interface ITokenGenerator
    {
        (string Token, DateTime ExpiresAt) Generate(
            User user,
            IEnumerable<string> roles,
            IEnumerable<string> permissions,
            Guid sessionId,
            Guid? collectorId = null
        );
    }
}
