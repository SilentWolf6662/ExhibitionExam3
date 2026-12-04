using Exhibition.Web.ServiceInterfaces;
using Exhibition.Web.Services;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace Exhibition.Web.Pages.Admin.Components
{
    /// <summary>
    /// Fælles logik for admin-siderne til de faste sider (Affaldshierarki og "Hvad sker der med...?"):
    /// hent udgivet indhold og kladde, gem som kladde, udgiv, slet kladden og nulstil til standard.
    /// TForm er det, der rettes i felterne, TContent er det, API'et gemmer. Siden selv viser kun sine felter
    /// inde i PageContentEditorFrame
    /// </summary>
    public abstract class PageContentEditorBase<TForm, TContent> : ComponentBase, IPageContentEditor
    {
        [Inject] protected IPageContentService PageContent { get; set; } = default!;
        [Inject] protected IAdminPageContentService AdminPageContent { get; set; } = default!;
        [Inject] protected DialogService Dialogs { get; set; } = default!;
        [Inject] private NotificationService Notifications { get; set; } = default!;

        // ---------- Det, hver side udfylder ----------

        // Sidens nøgle i API'et (PageContentKeys)
        protected abstract string Key { get; }

        // Standard-indholdet med sidens egne ord, fx "standard-trinnene"
        protected abstract string DefaultsName { get; }

        protected abstract IEnumerable<TContent> Defaults { get; }

        protected abstract Task<IReadOnlyList<TContent>?> FetchPublishedAsync();
        protected abstract Task<IReadOnlyList<TContent>?> FetchDraftAsync();
        protected abstract Task SendDraftAsync(List<TContent> content);
        protected abstract Task SendPublishAsync(List<TContent> content);

        protected abstract TForm ToForm(TContent content);
        protected abstract TContent ToContent(TForm form);

        // Kaldes, når indholdet er hentet, fx for at vælge den første ting
        protected virtual void OnContentLoaded() { }

        // ---------- Tilstand ----------

        // Felterne på siden. null = ikke hentet endnu
        protected List<TForm>? Items { get; private set; }

        public bool IsLoaded => Items is not null;
        public string? LoadError { get; private set; }
        public bool IsPublished { get; private set; }
        public bool HasDraft { get; private set; }
        public SaveBarAction Busy { get; private set; }
        public string? SaveError { get; private set; }

        // Det sidst gemte (kladde eller udgivet) som tekst, så "Ikke gemt" kan vises
        private string? savedSnapshot;

        public bool HasChanges => Items is not null && PageContentForms.Snapshot(CurrentContent()) != savedSnapshot;

        private List<TContent> CurrentContent() => Items!.Select(ToContent).ToList();

        // ---------- Handlinger ----------

        protected override Task OnInitializedAsync() => LoadAsync();

        public async Task LoadAsync()
        {
            LoadError = null;
            SaveError = null;
            Items = null;

            try
            {
                // Det udgivne og kladden hentes samtidig
                var publishedTask = FetchPublishedAsync();
                var draftTask = FetchDraftAsync();
                var published = await publishedTask;
                var draft = await draftTask;

                IsPublished = published is not null;
                HasDraft = draft is not null;

                // Admin fortsætter på kladden, ellers det udgivne, ellers standard-indholdet
                var content = draft ?? published ?? Defaults.ToList();
                Items = content.Select(ToForm).ToList();
                savedSnapshot = PageContentForms.Snapshot(CurrentContent());
                OnContentLoaded();
            }
            catch (AdminApiException ex)
            {
                LoadError = ex.Message;
            }
            catch (Exception ex) when (PageContentService.IsApiUnavailable(ex))
            {
                LoadError = "Indholdet kunne ikke hentes. Prøv igen om lidt.";
            }
        }

        // Gemmes, men skærmene viser stadig det udgivne
        public Task SaveDraftAsync() => SaveAsync(SaveBarAction.Draft, async content =>
        {
            await SendDraftAsync(content);
            HasDraft = true;
            Notifications.Notify(NotificationSeverity.Info, "Gemt som kladde",
                "Skærmene viser det først, når du trykker \"Udgiv på skærmene\".");
        });

        // Skærmene viser det med det samme, og kladden er brugt op
        public Task PublishAsync() => SaveAsync(SaveBarAction.Publish, async content =>
        {
            await SendPublishAsync(content);
            IsPublished = true;
            HasDraft = false;
            Notifications.Notify(NotificationSeverity.Success, "Udgivet", "Skærmene viser nu det nye indhold.");
        });

        public async Task DiscardDraftAsync()
        {
            var confirmed = await Dialogs.Confirm(
                "Vil du slette kladden? Skærmene viser stadig det udgivne indhold. Det kan ikke fortrydes.",
                "Slet kladde",
                new ConfirmOptions { OkButtonText = "Slet kladde", CancelButtonText = "Annuller" });

            if (confirmed != true)
                return;

            try
            {
                await AdminPageContent.DiscardDraftAsync(Key);
                Notifications.Notify(NotificationSeverity.Success, "Kladden er slettet", "Du ser nu det indhold, skærmene viser.");
                await LoadAsync();
            }
            catch (AdminApiException ex)
            {
                Notifications.Notify(NotificationSeverity.Error, "Kunne ikke slette kladden", ex.Message);
            }
        }

        public async Task ResetAsync()
        {
            var confirmed = await Dialogs.Confirm(
                $"Vil du slette det udgivne indhold og kladden, så siden viser {DefaultsName} igen? Det kan ikke fortrydes.",
                "Nulstil til standard",
                new ConfirmOptions { OkButtonText = "Nulstil", CancelButtonText = "Annuller" });

            if (confirmed != true)
                return;

            try
            {
                await AdminPageContent.ResetAsync(Key);
                Notifications.Notify(NotificationSeverity.Success, "Nulstillet", $"Siden viser {DefaultsName} igen.");
                await LoadAsync();
            }
            catch (AdminApiException ex)
            {
                Notifications.Notify(NotificationSeverity.Error, "Kunne ikke nulstille", ex.Message);
            }
        }

        // Fælles for kladde og udgivelse: viser hvilken knap der arbejder, og API'ets fejl under knapperne
        private async Task SaveAsync(SaveBarAction action, Func<List<TContent>, Task> save)
        {
            Busy = action;
            SaveError = null;

            try
            {
                var content = CurrentContent();
                await save(content);
                savedSnapshot = PageContentForms.Snapshot(content);
            }
            catch (AdminApiException ex)
            {
                SaveError = ex.Message;
            }
            finally
            {
                Busy = SaveBarAction.None;
            }
        }
    }
}
