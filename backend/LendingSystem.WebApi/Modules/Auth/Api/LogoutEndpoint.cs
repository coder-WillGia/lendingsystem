using System;
using System.Security.Claims;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Repositories;
using LendingSystem.WebApi.Modules.Shared.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class LogoutEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/logout", Handle)
               .WithName("Logout")
               .WithTags("Auth")
               .RequireAuthorization() // Debe estar autenticado para revocar su sesión
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized);
        }

        private static async Task<IResult> Handle(
            HttpContext httpContext,
            ClaimsPrincipal claimsPrincipal,
            IUserSessionRepository sessionRepository)
        {
            var jtiClaim = claimsPrincipal.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti)?.Value;
            
            if (!string.IsNullOrEmpty(jtiClaim) && Guid.TryParse(jtiClaim, out var sessionId))
            {
                var session = await sessionRepository.GetBySessionIdAsync(sessionId);
                if (session != null)
                {
                    session.Revoke();
                    await sessionRepository.SaveChangesAsync();
                }
            }

            // Borrar la cookie 'LendingSystem.Auth' en el cliente
            httpContext.Response.Cookies.Delete("LendingSystem.Auth", new CookieOptions
            {
                HttpOnly = true,
                Secure   = httpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax
            });

            return Results.Ok(new { Message = "Sesión cerrada correctamente." });
        }
    }
}
