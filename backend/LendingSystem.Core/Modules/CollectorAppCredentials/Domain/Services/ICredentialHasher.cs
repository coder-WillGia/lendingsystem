namespace LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Services
{
    public interface ICredentialHasher
    {
        string HashCredential(string credentialPlainText);
    }
}
