using System.Text.Json;
using FactService.DomainLib.Entities;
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

    // Forsidens id, hvis faktasiden er en underside. Faktasider gemt før undersider kom til har ikke feltet
    public static Guid? ParentId(IReadOnlyDictionary<string, string> fields) =>
        fields.TryGetValue(RedisKeys.FactPageFields.ParentFactPageId, out var value) && Guid.TryParse(value, out var id)
            ? id
            : null;

    // Udgivet eller kladde. Faktasider gemt før kladder kom til har ikke feltet, og de er udgivet
    public static bool IsPublished(IReadOnlyDictionary<string, string> fields) =>
        !fields.TryGetValue(RedisKeys.FactPageFields.IsPublished, out var value) || !bool.TryParse(value, out var published) || published;

    // Den udgivne udgave. Mangler feltet (ældre data) eller er det tomt, er der ingen
    public static PublishedFactPage? Published(IReadOnlyDictionary<string, string> fields) =>
        fields.TryGetValue(RedisKeys.FactPageFields.Published, out var json) && !string.IsNullOrEmpty(json)
            ? JsonSerializer.Deserialize<PublishedFactPage>(json)
            : null;

    // true hvis en anden faktaside har faktasiden som forside
    public static async Task<bool> HasSubpagesAsync(IDatabase db, Guid factPageId)
    {
        foreach (var pageId in await db.SetMembersAsync(RedisKeys.FactPageIds))
        {
            var parent = await db.HashGetAsync(RedisKeys.FactPage(Guid.Parse(pageId.ToString())), RedisKeys.FactPageFields.ParentFactPageId);
            if (Guid.TryParse(parent.ToString(), out var parentId) && parentId == factPageId)
                return true;
        }

        return false;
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
