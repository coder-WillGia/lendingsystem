namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.VerifyLauncherSecret
{
    public sealed record VerifyLauncherSecretResult(
        bool IsValid,
        string Message
    );
}
