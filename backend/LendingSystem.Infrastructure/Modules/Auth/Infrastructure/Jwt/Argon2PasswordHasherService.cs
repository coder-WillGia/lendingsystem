using System;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using LendingSystem.Core.Modules.Auth.Application.Login;

namespace LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt
{
    /// <summary>
    /// OWASP Recommended Argon2id Implementation of IPasswordHasherService.
    /// Uses 64MB memory, 3 iterations, and 2 degrees of parallelism.
    /// Serializes hash in standard Modular Crypt Format (MCF):
    /// $argon2id$v=19$m=65536,t=3,p=2$saltBase64$hashBase64
    /// </summary>
    public sealed class Argon2PasswordHasherService : IPasswordHasherService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int MemorySize = 65536; // 64 MB
        private const int Iterations = 3;
        private const int Parallelism = 2;

        public string Hash(string plainPassword)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            var hash = HashPasswordWithArgon2(plainPassword, salt);

            var saltBase64 = Convert.ToBase64String(salt);
            var hashBase64 = Convert.ToBase64String(hash);

            // Return in standard MCF format
            return $"$argon2id$v=19$m={MemorySize},t={Iterations},p={Parallelism}${saltBase64}${hashBase64}";
        }

        public bool Verify(string hashedPassword, string plainPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(hashedPassword) || !hashedPassword.StartsWith("$argon2id$"))
                {
                    return false;
                }

                var parts = hashedPassword.Split('$');
                if (parts.Length < 6)
                {
                    return false;
                }

                // parts[1] = "argon2id"
                // parts[2] = "v=19"
                // parts[3] = "m=65536,t=3,p=2" (params)
                // parts[4] = salt (Base64)
                // parts[5] = hash (Base64)

                var paramsPart = parts[3];
                var mSize = MemorySize;
                var tIterations = Iterations;
                var pParallelism = Parallelism;

                foreach (var param in paramsPart.Split(','))
                {
                    var kv = param.Split('=');
                    if (kv.Length == 2)
                    {
                        if (kv[0] == "m") mSize = int.Parse(kv[1]);
                        else if (kv[0] == "t") tIterations = int.Parse(kv[1]);
                        else if (kv[0] == "p") pParallelism = int.Parse(kv[1]);
                    }
                }

                var salt = Convert.FromBase64String(parts[4]);
                var expectedHash = Convert.FromBase64String(parts[5]);

                using (var argon2 = new Argon2id(Encoding.UTF8.GetBytes(plainPassword)))
                {
                    argon2.Salt = salt;
                    argon2.MemorySize = mSize;
                    argon2.Iterations = tIterations;
                    argon2.DegreeOfParallelism = pParallelism;

                    var computedHash = argon2.GetBytes(expectedHash.Length);
                    return CryptographicOperations.FixedTimeEquals(expectedHash, computedHash);
                }
            }
            catch
            {
                return false;
            }
        }

        private byte[] HashPasswordWithArgon2(string password, byte[] salt)
        {
            using (var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                argon2.Salt = salt;
                argon2.MemorySize = MemorySize;
                argon2.Iterations = Iterations;
                argon2.DegreeOfParallelism = Parallelism;

                return argon2.GetBytes(HashSize);
            }
        }
    }
}
