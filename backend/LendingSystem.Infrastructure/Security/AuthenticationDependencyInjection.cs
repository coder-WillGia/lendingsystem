using System.Text;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace LendingSystem.Infrastructure.Security
{
    public static class AuthenticationDependencyInjection
    {
        public static IServiceCollection AddAuthenticationInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                            ?? configuration["JwtSettings:SecretKey"]
                            ?? throw new InvalidOperationException("JWT Secret Key is missing from configuration.");
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                            ?? configuration["JwtSettings:Issuer"]
                            ?? "LendingSystem.Api";
            var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                              ?? configuration["JwtSettings:Audience"]
                              ?? "LendingSystem.Clients";
            var jwtExpStr = Environment.GetEnvironmentVariable("JWT_EXPIRATION_MINUTES");
            var jwtExpMinutes = int.TryParse(jwtExpStr, out var parsedExp) ? parsedExp : 480;

            var jwtSettings = new JwtSettings
            {
                SecretKey = jwtSecret,
                Issuer = jwtIssuer,
                Audience = jwtAudience,
                ExpirationMinutes = jwtExpMinutes
            };

            services.AddSingleton(jwtSettings);
            services.AddSingleton<IPasswordHasherService, Argon2PasswordHasherService>();
            services.AddScoped<LendingSystem.Core.Modules.Auth.Application.Services.IPasswordGenerator, PasswordGenerator>();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                        ClockSkew = TimeSpan.Zero
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            System.Console.WriteLine($"[JWT Auth] Failed: {context.Exception.Message}");
                            return Task.CompletedTask;
                        },
                        OnMessageReceived = context =>
                        {
                            var authHeader = context.Request.Headers["Authorization"].ToString();
                            if (string.IsNullOrWhiteSpace(authHeader))
                            {
                                var token = context.Request.Cookies["LendingSystem.Auth"];
                                if (!string.IsNullOrWhiteSpace(token))
                                {
                                    context.Token = token;
                                }
                            }

                            return Task.CompletedTask;
                        },
                        OnTokenValidated = async context =>
                        {
                            var sessionRepo = context.HttpContext.RequestServices.GetRequiredService<IUserSessionRepository>();
                            var jtiClaim = context.Principal?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti)?.Value;

                            if (string.IsNullOrWhiteSpace(jtiClaim) || !Guid.TryParse(jtiClaim, out var sessionId))
                            {
                                System.Console.WriteLine("[JWT Auth] Token lacks a valid JTI/SessionID claim.");
                                context.Fail("Token JWT no contiene un Session ID (jti) válido.");
                                return;
                            }

                            var session = await sessionRepo.GetBySessionIdAsync(sessionId);
                            if (session == null)
                            {
                                System.Console.WriteLine($"[JWT Auth] Session {sessionId} not found in DB.");
                                context.Fail("La sesión no existe.");
                                return;
                            }
                            if (!session.IsActive)
                            {
                                System.Console.WriteLine($"[JWT Auth] Session {sessionId} is inactive (is_active = false).");
                                context.Fail("La sesión no está activa.");
                                return;
                            }
                            if (session.ExpiresAt <= DateTime.UtcNow)
                            {
                                System.Console.WriteLine($"[JWT Auth] Session {sessionId} expired. ExpiresAt: {session.ExpiresAt:yyyy-MM-dd HH:mm:ss.fff}, UtcNow: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff}");
                                context.Fail("La sesión ha expirado.");
                                return;
                            }
                            if (session.RevokedAt != null)
                            {
                                System.Console.WriteLine($"[JWT Auth] Session {sessionId} is revoked (revoked_at = {session.RevokedAt:yyyy-MM-dd HH:mm:ss.fff}).");
                                context.Fail("La sesión fue revocada.");
                                return;
                            }

                            System.Console.WriteLine($"[JWT Auth] Session {sessionId} validated successfully.");
                            session.UpdateActivity();
                            await sessionRepo.SaveChangesAsync();
                        }
                    };
                });

            return services;
        }
    }
}
