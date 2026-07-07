namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.GetLauncherSecret
{
    public sealed record GetLauncherSecretResult(
        string LauncherCode,
        bool IsActive
    );
}
