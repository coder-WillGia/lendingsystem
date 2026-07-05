using System;
using System.Security.Cryptography;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;

namespace LendingSystem.Infrastructure.Modules.CollectorAppCredentials
{
    public sealed class CollectorCredentialGenerator : ICollectorCredentialGenerator
    {
        private readonly ICredentialHasher _credentialHasher;

        public CollectorCredentialGenerator(ICredentialHasher credentialHasher)
        {
            _credentialHasher = credentialHasher;
        }

        public GeneratedCredentialResult Generate()
        {
            byte[] randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            string secureRandom = Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            string plainText = $"LSC_live_{secureRandom}";
            string prefix = plainText.Substring(0, 16);
            string hash = _credentialHasher.HashCredential(plainText);

            return new GeneratedCredentialResult(plainText, prefix, hash);
        }
    }
}
