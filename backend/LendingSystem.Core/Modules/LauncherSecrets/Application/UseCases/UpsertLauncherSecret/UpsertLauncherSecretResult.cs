namespace LendingSystem.Core.Modules.LauncherSecrets.Application.UseCases.UpsertLauncherSecret
{
    public sealed record UpsertLauncherSecretResult(
        string LauncherCode,
        bool IsActive
    );
}
