using MediatR;

namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.VerifyLauncherSecret
{
    public sealed record VerifyLauncherSecretCommand(
        string Credential,
        string LauncherCode
    ) : IRequest<Result<VerifyLauncherSecretResult>>;
}
