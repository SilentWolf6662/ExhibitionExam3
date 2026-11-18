using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

// Admin der logger ind og retter indhold online via en PC
public class Administrator
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty; // Aldrig adgangskoden i klartekst

    private Administrator() { } // Til EF Core

    // Domænet får et færdigt hash, selve hashingen sker i InfrastructureLib
    public Administrator(string username, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("Brugernavn mangler");

        if (username.Trim().Length > 50)
            throw new DomainException("Brugernavnet må højst være 50 tegn");

        Id = Guid.NewGuid();
        Username = username.Trim().ToLowerInvariant(); // Så "Admin" og "admin" er den samme bruger
        ChangePassword(passwordHash);
    }

    // Bruges både ved oprettelse og når admin skifter adgangskode
    public void ChangePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Adgangskode mangler");

        PasswordHash = passwordHash;
    }
}
