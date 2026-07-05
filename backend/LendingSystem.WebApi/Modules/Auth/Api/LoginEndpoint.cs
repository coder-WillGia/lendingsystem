using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Application.Login;
using LendingSystem.WebApi.Modules.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Auth.Api
{
    public sealed class LoginEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/login", Handle)
               .WithName("Login")
               .WithTags("Auth")
               .AllowAnonymous()
               .Produces<LoginResponse>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status400BadRequest);
        }

        private static async Task<IResult> Handle(
            LoginRequest request,
            HttpContext httpContext,
            ISender sender,
            FluentValidation.IValidator<LoginCommand> validator)
        {
            if (string.IsNullOrWhiteSpace(request.Email) && string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { Message = "El correo electrónico y la contraseña son obligatorios." });
            }

            var command = new LoginCommand(request.Email ?? string.Empty, request.Password ?? string.Empty);

            var validationResult = await validator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(new { Message = validationResult.Errors[0].ErrorMessage });
            }

            try
            {
                var response = await sender.Send(command);

                // Configurar la Cookie Segura HttpOnly con el Token JWT
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure   = httpContext.Request.IsHttps, // Solo requiere Secure (SSL) si la llamada es por HTTPS
                    SameSite = SameSiteMode.Lax,
                    Expires  = response.ExpiresAt
                };

                httpContext.Response.Cookies.Append("LendingSystem.Auth", response.Token, cookieOptions);

                return Results.Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Results.Json(new { Message = ex.Message }, statusCode: StatusCodes.Status401Unauthorized);
            }
        }

        private sealed record LoginRequest(string Email, string Password);
    }
}
