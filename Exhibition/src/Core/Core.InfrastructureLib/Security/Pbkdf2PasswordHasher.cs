using System.Security.Cryptography;
using Core.ApplicationLib.Security;

namespace Core.InfrastructureLib.Security;

/// <summary>
/// Hasher adgangskoder med PBKDF2 (SHA-256) og et tilfældigt salt pr. adgangskode. Indbygget i .NET, ingen pakker.
/// Gemmes som "iterationer.salt.hash" (Base64), så iterationerne kan hæves senere uden at gamle hashes går i stykker.
/// </summary>
public class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations))
            return false;

        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expected.Length);

        // Sammenligner i konstant tid, så svartiden ikke afslører hvor meget der passer
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
