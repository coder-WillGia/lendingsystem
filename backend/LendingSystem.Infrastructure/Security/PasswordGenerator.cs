using System;
using System.Security.Cryptography;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Auth.Application.Services;

namespace LendingSystem.Infrastructure.Security
{
    public sealed class PasswordGenerator : IPasswordGenerator
    {
        private readonly IPasswordHasherService _passwordHasher;

        public PasswordGenerator(IPasswordHasherService passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string GenerateSecurePasswordHash()
        {
            byte[] randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            string randomPlainTextPassword = Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            return _passwordHasher.Hash(randomPlainTextPassword);
        }
    }
}
