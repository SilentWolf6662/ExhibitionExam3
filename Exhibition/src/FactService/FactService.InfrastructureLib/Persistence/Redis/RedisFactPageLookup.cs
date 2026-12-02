using System.Text.Json;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Faktasiden gemmer listen over sine faktabokse og mediebokse (FactBoxIds/MediaBoxIds).
/// Bokse gemt før FactPageId kom med i deres egen hash, kan kun findes via den liste.
/// Bruges af query handlers og repositories, så gamle bokse stadig vises, kan rettes og kan slettes
/// </summary>
internal static class RedisFactPageLookup
{
    // Id'erne på boksene i faktasidens liste (field = FactPageFields.FactBoxIds eller MediaBoxIds)
    public static async Task<HashSet<Guid>> BoxIdsOnPageAsync(IDatabase db, Guid factPageId, string field)
    {
        var json = await db.HashGetAsync(RedisKeys.FactPage(factPageId), field);
        return json.IsNullOrEmpty
            ? []
            : (JsonSerializer.Deserialize<List<Guid>>(json.ToString()) ?? []).ToHashSet();
    }

    // Finder faktasiden, hvis liste indeholder boksen. Guid.Empty hvis ingen
    public static async Task<Guid> FindOwnerPageAsync(IDatabase db, Guid boxId, string field)
    {
        foreach (var pageId in await db.SetMembersAsync(RedisKeys.FactPageIds))
        {
            var id = Guid.Parse(pageId.ToString());
            if ((await BoxIdsOnPageAsync(db, id, field)).Contains(boxId))
                return id;
        }

        return Guid.Empty;
    }
}
