namespace Core.ApplicationLib.Security;

/// <summary>
/// Hasher og tjekker adgangskoder. Implementeres i Infrastructure
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
