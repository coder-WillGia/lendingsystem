namespace LendingSystem.Core.Modules.Auth.Application.Login
{
    /// <summary>
    /// Hexagonal port for password verification.
    /// Keeps the Core layer free from ASP.NET Identity dependencies.
    /// </summary>
    public interface IPasswordHasherService
    {
        bool Verify(string hashedPassword, string plainPassword);
        string Hash(string plainPassword);
    }
}
