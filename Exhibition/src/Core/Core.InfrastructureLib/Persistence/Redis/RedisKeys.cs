namespace Core.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Fælles nøgle-format for Redis, så repository (skriv) og query handler (læs) bruger samme struktur.
/// En udstilling gemmes som et hash: "exhibition:{id}" med felterne Id, Title og Description.
/// Alle udstillings-id'er ligger i et set: "exhibitions".
/// </summary>
public static class RedisKeys
{
    public const string ExhibitionIds = "exhibitions";

    public static string Exhibition(Guid id) => $"exhibition:{id}";

    public static class ExhibitionFields
    {
        public const string Id = "Id";
        public const string Title = "Title";
        public const string Description = "Description";
    }

    // En admin gemmes som et hash: "administrator:{id}" med felterne Id, Username og PasswordHash.
    // Hashen "administrator-usernames" slår op fra brugernavn til id (bruges ved login og til at sikre unikke navne)
    public const string AdministratorUsernames = "administrator-usernames";

    public static string Administrator(Guid id) => $"administrator:{id}";

    public static class AdministratorFields
    {
        public const string Id = "Id";
        public const string Username = "Username";
        public const string PasswordHash = "PasswordHash";
    }
}
