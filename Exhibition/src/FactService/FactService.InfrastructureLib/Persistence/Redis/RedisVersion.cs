using StackExchange.Redis;

namespace FactService.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Optimistisk concurrency i Redis. Hver hash har et "Version"-felt, der stiger med 1 ved hver opdatering.
/// En opdatering gemmes kun, hvis versionen stadig er den samme som da data blev hentet.
/// Ellers har en anden gemt imellem, og transaktionen afvises i stedet for at overskrive deres ændring.
/// Version 0 betyder at feltet ikke findes endnu (nyoprettet, eller gemt før feltet blev indført).
/// </summary>
public static class RedisVersion
{
    public const string Field = "Version";

    // Læser versionen fra en hentet hash. Mangler version-feltet, er versionen 0
    public static int Read(IReadOnlyDictionary<string, string> fields) =>
        fields.TryGetValue(Field, out var version) ? int.Parse(version) : 0;

    // Transaktionen udføres kun hvis nøglen stadig findes og har den forventede version.
    // Redis tjekker betingelserne og udfører kommandoerne samlet, så ingen anden kan nå at skrive imellem
    public static void AddConditions(ITransaction transaction, RedisKey key, int expectedVersion)
    {
        transaction.AddCondition(Condition.KeyExists(key));
        transaction.AddCondition(expectedVersion == 0
            ? Condition.HashNotExists(key, Field)
            : Condition.HashEqual(key, Field, expectedVersion));
    }
}
