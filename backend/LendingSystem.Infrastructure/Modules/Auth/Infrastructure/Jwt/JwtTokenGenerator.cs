using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt
{
    public sealed class JwtTokenGenerator : ITokenGenerator
    {
        private readonly JwtSettings _settings;

        public JwtTokenGenerator(JwtSettings settings)
        {
            _settings = settings;
        }

        public (string Token, DateTime ExpiresAt) Generate(
            User user,
            IEnumerable<string> roles,
            IEnumerable<string> permissions,
            Guid sessionId,
            Guid? collectorId = null)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Name,  user.FullName),
                new(JwtRegisteredClaimNames.Jti,   sessionId.ToString()),
            };

            if (user.TenantId.HasValue)
            {
                claims.Add(new Claim("tenant_id", user.TenantId.Value.ToString()));
            }
            else
            {
                if (!roles.Contains("SuperAdmin"))
                {
                    throw new InvalidOperationException("Non-SuperAdmin users must be assigned to a tenant.");
                }
            }

            if (collectorId.HasValue)
            {
                claims.Add(new Claim("collector_id", collectorId.Value.ToString()));
            }

            // Add role claims
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            // Add permission claims (used by PermissionAuthorizationHandler)
            claims.AddRange(permissions.Select(p => new Claim("permissions", p)));

            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer:             _settings.Issuer,
                audience:           _settings.Audience,
                claims:             claims,
                notBefore:          DateTime.UtcNow,
                expires:            expiresAt,
                signingCredentials: creds
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
