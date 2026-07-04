using Microsoft.AspNetCore.Identity;

namespace LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt
{
    /// <summary>
    /// ASP.NET Identity implementation of IPasswordHasherService.
    /// Lives in Infrastructure so Core stays free of Identity references.
    /// </summary>
    public sealed class AspNetPasswordHasherService : Core.Modules.Auth.Application.Login.IPasswordHasherService
    {
        private readonly IPasswordHasher<object> _hasher = new PasswordHasher<object>();

        public bool Verify(string hashedPassword, string plainPassword)
        {
            var result = _hasher.VerifyHashedPassword(null!, hashedPassword, plainPassword);
            return result != PasswordVerificationResult.Failed;
        }

        public string Hash(string plainPassword)
            => _hasher.HashPassword(null!, plainPassword);
    }
}
