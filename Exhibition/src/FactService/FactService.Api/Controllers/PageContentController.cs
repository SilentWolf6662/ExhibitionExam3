using Exhibition.ContractsLib.Content;
using Exhibition.SharedKernelLib.Exceptions;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Exhibition.SharedKernelLib.Security;

namespace FactService.Api.Controllers;

// Indholdet på de faste sider. Sidernes layout ligger i web-appen, her gemmes kun det, der står på dem.
// PUT {side} udgiver til skærmene. PUT {side}/draft gemmer en kladde, som kun admin ser, indtil den udgives.
// 404 på GET {side} betyder at intet er udgivet, så web-appen viser sit indbyggede standard-indhold
[Route("api/page-content")]
[ApiController]
[Tags("Page-Content")]
public class PageContentController(
    ISaveWasteHierarchyHandler saveWasteHierarchy,
    ISaveMaterialJourneysHandler saveMaterialJourneys,
    IDiscardPageContentDraftHandler discardDraft,
    IResetPageContentHandler reset,
    IPageContentQueries queries) : ControllerBase
{
    private const string Draft = "/draft";

    // ---------- Affaldshierarki ----------

    // GET published waste hierarchy
    [HttpGet(PageContentKeys.WasteHierarchy)] // api/page-content/affaldshierarki
    [EndpointSummary("Get the published waste hierarchy steps")]
    [EndpointDescription("Returns the five steps, best solution first. 404 if nothing is published, then the web app shows its built-in content.")]
    [ProducesResponseType<IReadOnlyList<WasteStepContent>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWasteHierarchyAsync() =>
        OkOrNotFound(await queries.GetWasteHierarchyAsync());

    // PUT publish waste hierarchy
    [HttpPut(PageContentKeys.WasteHierarchy)] // api/page-content/affaldshierarki
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Publish the waste hierarchy steps")]
    [EndpointDescription("Publishes to the screens and removes any draft. Exactly five steps are required, each with title, icon, #rrggbb color, description, example, Otto's tip and pose.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> PublishWasteHierarchyAsync(IReadOnlyList<WasteStepContent> request) =>
        SaveAsync(() => saveWasteHierarchy.HandleAsync(new WasteHierarchySaveCommand(ToDtos(request), AsDraft: false)));

    // GET waste hierarchy draft
    [HttpGet(PageContentKeys.WasteHierarchy + Draft)] // api/page-content/affaldshierarki/draft
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Kladden er kun for administratorer
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Get the waste hierarchy draft")]
    [EndpointDescription("Returns the saved draft, which the screens do not show. 404 if there is no draft.")]
    [ProducesResponseType<IReadOnlyList<WasteStepContent>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWasteHierarchyDraftAsync() =>
        OkOrNotFound(await queries.GetWasteHierarchyAsync(draft: true));

    // PUT waste hierarchy draft
    [HttpPut(PageContentKeys.WasteHierarchy + Draft)] // api/page-content/affaldshierarki/draft
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Save the waste hierarchy as a draft")]
    [EndpointDescription("Saves the steps as a draft. Same rules as publishing, but the screens keep showing the published content.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> SaveWasteHierarchyDraftAsync(IReadOnlyList<WasteStepContent> request) =>
        SaveAsync(() => saveWasteHierarchy.HandleAsync(new WasteHierarchySaveCommand(ToDtos(request), AsDraft: true)));

    // ---------- Hvad sker der med...? ----------

    // GET published material journeys
    [HttpGet(PageContentKeys.MaterialJourneys)] // api/page-content/hvad-sker-der-med
    [EndpointSummary("Get the published material journeys")]
    [EndpointDescription("Returns the things Otto can tell the story about, with their lines. 404 if nothing is published, then the web app shows its built-in content.")]
    [ProducesResponseType<IReadOnlyList<MaterialJourneyContent>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMaterialJourneysAsync() =>
        OkOrNotFound(await queries.GetMaterialJourneysAsync());

    // PUT publish material journeys
    [HttpPut(PageContentKeys.MaterialJourneys)] // api/page-content/hvad-sker-der-med
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Publish the material journeys")]
    [EndpointDescription("Publishes all things and their lines to the screens and removes any draft. A line with answers is a question and needs 2-4 answers, a valid correct answer and an explanation.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> PublishMaterialJourneysAsync(IReadOnlyList<MaterialJourneyContent> request) =>
        SaveAsync(() => saveMaterialJourneys.HandleAsync(new MaterialJourneysSaveCommand(ToDtos(request), AsDraft: false)));

    // GET material journeys draft
    [HttpGet(PageContentKeys.MaterialJourneys + Draft)] // api/page-content/hvad-sker-der-med/draft
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Kladden er kun for administratorer
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Get the material journeys draft")]
    [EndpointDescription("Returns the saved draft, which the screens do not show. 404 if there is no draft.")]
    [ProducesResponseType<IReadOnlyList<MaterialJourneyContent>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMaterialJourneysDraftAsync() =>
        OkOrNotFound(await queries.GetMaterialJourneysAsync(draft: true));

    // PUT material journeys draft
    [HttpPut(PageContentKeys.MaterialJourneys + Draft)] // api/page-content/hvad-sker-der-med/draft
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Save the material journeys as a draft")]
    [EndpointDescription("Saves the things and lines as a draft. Same rules as publishing, but the screens keep showing the published content.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> SaveMaterialJourneysDraftAsync(IReadOnlyList<MaterialJourneyContent> request) =>
        SaveAsync(() => saveMaterialJourneys.HandleAsync(new MaterialJourneysSaveCommand(ToDtos(request), AsDraft: true)));

    // ---------- Fælles for begge sider ----------

    // DELETE draft
    [HttpDelete("{key}" + Draft)] // api/page-content/{key}/draft
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Discard the draft of a fixed page")]
    [EndpointDescription("Deletes the draft. The published content on the screens is unchanged. 404 if the page has no draft.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DiscardDraftAsync(string key)
    {
        try
        {
            await discardDraft.HandleAsync(new PageContentDiscardDraftCommand(key));
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ConcurrencyException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // DELETE published content and draft (back to the built-in content)
    [HttpDelete("{key}")] // api/page-content/{key}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Reset a fixed page to its built-in content")]
    [EndpointDescription("Deletes the published content and any draft for the page (\"affaldshierarki\" or \"hvad-sker-der-med\"), so the web app shows its built-in content again.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetAsync(string key)
    {
        try
        {
            await reset.HandleAsync(new PageContentResetCommand(key));
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // ---------- Hjælpemetoder ----------

    // null = intet gemt
    private IActionResult OkOrNotFound(object? content)
    {
        if (content is null)
            return NotFound();

        return Ok(content);
    }

    // Fælles for udgivelse og kladde: domænets fejl bliver til 400, og en anden der har gemt imens til 409
    private async Task<IActionResult> SaveAsync(Func<Task> save)
    {
        try
        {
            await save();
            return NoContent();
        }
        catch (ConcurrencyException ex)
        {
            return Conflict(ex.Message);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private static List<WasteStepDto> ToDtos(IReadOnlyList<WasteStepContent> steps) =>
        steps.Select(s => new WasteStepDto(s.Title, s.Icon, s.Color, s.Description, s.Example, s.OttoTip, s.Pose, s.Mirrored))
            .ToList();

    private static List<MaterialJourneyDto> ToDtos(IReadOnlyList<MaterialJourneyContent> journeys) =>
        journeys.Select(j => new MaterialJourneyDto(j.Name, j.Emoji, (j.Lines ?? []).Select(ToDto).ToList()))
            .ToList();

    private static JourneyLineDto ToDto(JourneyLineContent line) =>
        new(line.Text, line.Emoji, line.Pose, line.Mirrored, line.Answers, line.CorrectAnswer, line.Explanation);
}
