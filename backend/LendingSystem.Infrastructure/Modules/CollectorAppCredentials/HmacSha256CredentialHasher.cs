using System;
using System.Security.Cryptography;
using System.Text;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services;

namespace LendingSystem.Infrastructure.Modules.CollectorAppCredentials
{
    public sealed class HmacSha256CredentialHasher : ICredentialHasher
    {
        private readonly byte[] _key;

        public HmacSha256CredentialHasher()
        {
            var secret = Environment.GetEnvironmentVariable("APK_CREDENTIAL_HMAC_SECRET");
            if (string.IsNullOrEmpty(secret))
            {
                throw new InvalidOperationException("The environment variable 'APK_CREDENTIAL_HMAC_SECRET' is not configured.");
            }
            _key = Encoding.UTF8.GetBytes(secret);
        }

        public string HashCredential(string credentialPlainText)
        {
            using (var hmac = new HMACSHA256(_key))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(credentialPlainText));
                return Convert.ToHexString(hashBytes).ToLower();
            }
        }
    }
}
