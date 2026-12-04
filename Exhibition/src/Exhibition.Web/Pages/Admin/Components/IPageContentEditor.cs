namespace Exhibition.Web.Pages.Admin.Components
{
    // Det PageContentEditorFrame skal bruge fra en admin-side for en fast side (se PageContentEditorBase)
    public interface IPageContentEditor
    {
        bool IsLoaded { get; }
        string? LoadError { get; }

        // Der er ændringer, som hverken er gemt som kladde eller udgivet
        bool HasChanges { get; }
        bool HasDraft { get; }
        bool IsPublished { get; }

        SaveBarAction Busy { get; }
        string? SaveError { get; }

        Task LoadAsync();
        Task SaveDraftAsync();
        Task PublishAsync();
        Task DiscardDraftAsync();
        Task ResetAsync();
    }
}
