using MediatR;

namespace LendingSystem.Core.Modules.Auth.Application.Login
{
    public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
}
