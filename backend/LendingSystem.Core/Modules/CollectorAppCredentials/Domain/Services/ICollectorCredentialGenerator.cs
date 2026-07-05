namespace LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services
{
    public sealed record GeneratedCredentialResult(
        string PlainText,
        string Prefix,
        string Hash
    );

    public interface ICollectorCredentialGenerator
    {
        GeneratedCredentialResult Generate();
    }
}
