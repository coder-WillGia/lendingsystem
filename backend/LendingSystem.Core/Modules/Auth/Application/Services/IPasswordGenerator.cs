namespace LendingSystem.Core.Modules.Auth.Application.Services
{
    public interface IPasswordGenerator
    {
        string GenerateSecurePasswordHash();
    }
}
