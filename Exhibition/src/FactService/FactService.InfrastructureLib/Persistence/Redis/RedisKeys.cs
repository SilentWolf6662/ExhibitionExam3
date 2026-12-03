namespace FactService.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Fælles nøgle-format for Redis, så repository (skriv) og query handler (læs) bruger samme struktur.
/// En FactPage gemmes som et hash: "FactPage:{id}" med felterne Id, Title og ExhibitionIds.
/// Alle FactPage-id'er ligger i et set: "FactPages".
/// En FactBox gemmes som et hash: "FactBox:{id}" med felterne Id, Title og Content.
/// Alle FactBox-id'er ligger i et set: "FactBoxes".
/// En MediaBox gemmes som et hash: "MediaBox:{id}" med felterne Id, Context og MediaUrl.
/// Alle MediaBox-id'er ligger i et set: "MediaBoxes".
/// </summary>
public class RedisKeys
{
    public const string FactPageIds = "FactPages";

    public const string FactBoxIds = "FactBoxes";

    public const string MediaBoxIds = "MediaBoxes";

    public static string FactPage(Guid id) => $"FactPage:{id}";

    public static string FactBox(Guid id) => $"FactBox:{id}";

    public static string MediaBox(Guid id) => $"MediaBox:{id}";

    public static class FactPageFields
    {
        public const string Id = "Id";
        public const string Title = "Title";
        public const string ExhibitionIds = "ExhibitionIds";

        // Fakta-knapperne på udstillingernes startsider gemmes som JSON: [{ExhibitionId, Slot, Text}]
        public const string ExhibitionButtons = "ExhibitionButtons";

        // faktabox-id'erne gemmes som JSON: [[...], [...]]
        public const string FactBoxIds = "FactBoxIds";
        // mediebox-id'erne gemmes som JSON: [[...], [...]]
        public const string MediaBoxIds = "MediaBoxIds";
    }

    public static class FactBoxFields
    {
        public const string Id = "Id";
        public const string FactPageId = "FactPageId";
        public const string Title = "Title";
        public const string Content = "Content";
    }

    public static class MediaBoxFields
    {
        public const string Id = "Id";
        public const string FactPageId = "FactPageId";
        public const string Context = "Context";
        public const string MediaUrl = "MediaUrl";
    }
}
