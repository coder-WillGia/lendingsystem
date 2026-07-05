using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LendingSystem.Frontend.Controllers
{
    [ApiController]
    [Route("bff")]
    public sealed class AuthController : ControllerBase
    {
        private readonly ApiClient _apiClient;

        public AuthController(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginPayload payload)
        {
            if (string.IsNullOrWhiteSpace(payload.Email) || string.IsNullOrWhiteSpace(payload.Password))
            {
                return Redirect("/login?error=El%20correo%20electr%C3%B3nico%20y%20la%20contrase%C3%B1a%20son%20obligatorios.");
            }

            try
            {
                // El navegador postea al frontend, y el frontend obtiene el JWT del backend
                // para emitir la cookie HttpOnly real hacia el navegador.
                var response = await _apiClient.PostAsJsonAsync("auth/login", payload);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    var message = Uri.EscapeDataString(error?.Message ?? "Las credenciales son incorrectas.");
                    return Redirect($"/login?error={message}");
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result == null)
                {
                    return Redirect("/login?error=Respuesta%20de%20autenticaci%C3%B3n%20vac%C3%ADa.");
                }

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = HttpContext.Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = result.ExpiresAt,
                    Path = "/"
                };

                HttpContext.Response.Cookies.Append("LendingSystem.Auth", result.Token, cookieOptions);

                return Redirect(string.IsNullOrWhiteSpace(result.DefaultLandingRoute)
                    ? "/dashboard"
                    : result.DefaultLandingRoute);
            }
            catch (Exception)
            {
                return Redirect("/login?error=No%20se%20pudo%20establecer%20conexi%C3%B3n%20con%20el%20servidor%20backend.");
            }
        }

        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _apiClient.PostAsJsonAsync("auth/logout", new object());
            }
            catch { }

            HttpContext.Response.Cookies.Delete("LendingSystem.Auth", new CookieOptions
            {
                HttpOnly = true,
                Secure = HttpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

            return Redirect("/login");
        }

        public sealed class LoginPayload
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
        public sealed record ErrorResponse(string Message);
        public sealed record RouteDto(string Path, string Name, bool IsLanding);
        public sealed record LoginResponse(
            string Token,
            string FullName,
            string Email,
            Guid UserId,
            Guid? TenantId,
            string Role,
            List<string> Permissions,
            string DefaultLandingRoute,
            List<RouteDto> Routes,
            DateTime ExpiresAt
        );
    }
}
