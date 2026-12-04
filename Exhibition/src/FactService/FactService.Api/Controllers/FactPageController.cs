using Exhibition.ContractsLib;
using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Exhibition.SharedKernelLib.Security;

namespace FactService.Api.Controllers;

[Route("api/fact-page")]
[ApiController]
[Tags("Fact-Page")]
public class FactPageController(
    ICreateFactPageHandler create,
    IUpdateFactPageHandler update,
    IDeleteFactPageHandler delete,
    ILinkFactPageToExhibitionHandler linkToExhibition,
    IUnlinkFactPageFromExhibitionHandler unlinkFromExhibition,
    ISetFactPageButtonHandler setButton,
    ISetFactPageParentHandler setParent,
    ISetFactPagePublishedHandler setPublished,
    IDiscardFactPageChangesHandler discardChanges,
    IFactPageContentQueries content,
    IFactPageQueries queries) : ControllerBase
{
    // GET all factpages
    [HttpGet] // api/fact-page
    [EndpointSummary("Get all factpages")]
    [EndpointDescription("Returns every factpage. The list is empty if no factpages exist.")]
    [ProducesResponseType<IReadOnlyList<FactPageResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FactPageResponse>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(ShowDraft ? list : AsPublished(list));
    }

    // GET factpage by id
    [HttpGet("{factPageId:Guid}", Name = "GetFactPageById")] // api/fact-page/{factPageId}
    [EndpointSummary("Get a factpage by id")]
    [EndpointDescription("Returns the id, title and linked exhibition ids of a single factpage.")]
    [ProducesResponseType<FactPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FactPageResponse>> GetFactPageByIdAsync(Guid factPageId)
    {
        var factPage = await queries.GetFactPageByIdAsync(factPageId);

        // En kladde findes ikke for gæster
        if (factPage is null || (!factPage.IsPublished && !ShowDraft))
            return NotFound();

        return Ok(ShowDraft ? factPage : AsPublished([factPage])[0]);
    }

    // GET factpages for an exhibition
    [HttpGet("exhibition/{exhibitionId:Guid}")] // api/fact-page/exhibition/{exhibitionId}
    [EndpointSummary("Get factpages for an exhibition")]
    [EndpointDescription("Returns every factpage linked to the exhibition. The list is empty if none are linked.")]
    [ProducesResponseType<IReadOnlyList<FactPageResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<FactPageResponse>>> GetFactPagesByExhibitionIdAsync(Guid exhibitionId)
    {
        var list = await queries.GetFactPagesByExhibitionIdAsync(exhibitionId);

        if (list is null)
            return NotFound();

        if (!ShowDraft)
            list = AsPublished(list);

        // 200 Også OK med tom liste, hvis ingen factpages er koblet til udstillingen
        return Ok(list);
    }

    // POST create factpage
    [HttpPost] // api/fact-page
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Create a factpage")]
    [EndpointDescription("Creates a new factpage. Title is required. Returns the new id and a location header to the factpage.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> CreateFactPage(FactPageCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new FactPageCreateCommand(
                request.Title,
                (request.FactBoxes ?? []).Select(q => new NewFactBoxDto(q.Title, q.Content)),
                (request.MediaBoxes ?? []).Select(q => new NewMediaBoxDto(q.Context, q.MediaUrl))
                ));

            // 201 Created med Location-header til GET api/fact-page/{id}
            return CreatedAtRoute("GetFactPageById", new { factPageId = id }, id);
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende titel) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    // PUT update factpage
    [HttpPut("{factPageId:Guid}")] // api/fact-page/{factPageId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update a factpage")]
    [EndpointDescription("Changes the title of an existing factpage. Title is required.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFactPage(Guid factPageId, FactPageUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new FactPageUpdateCommand(factPageId, request.Title));

            // 204 No Content, ændringen er gemt
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE factpage
    [HttpDelete("{factPageId:Guid}")] // api/fact-page/{factPageId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete a factpage")]
    [EndpointDescription("Deletes a factpage by id.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFactPage(Guid factPageId)
    {
        try
        {
            await delete.HandleAsync(new FactPageDeleteCommand(factPageId));

            // 204 No Content, factpage er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST link factpage to exhibition
    [HttpPost("{factPageId:Guid}/exhibition/{exhibitionId:Guid}")] // api/fact-page/{factPageId}/exhibition/{exhibitionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Link a factpage to an exhibition")]
    [EndpointDescription("Adds the exhibition to the factpage. A factpage can be linked to several exhibitions, but only once to each.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> LinkFactPageToExhibition(Guid factPageId, Guid exhibitionId)
    {
        try
        {
            await linkToExhibition.HandleAsync(new LinkFactPageToExhibitionCommand(factPageId, exhibitionId));

            // 204 No Content, koblingen er gemt
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ConcurrencyException ex)
        {
            // En anden har gemt imellem, så ændringen afvises i stedet for at overskrive deres
            return Conflict(ex.Message);
        }
        catch (DomainException ex)
        {
            // 400 fx hvis factpage allerede er koblet til udstillingen
            return BadRequest(ex.Message);
        }
    }

    // DELETE unlink factpage from exhibition
    [HttpDelete("{factPageId:Guid}/exhibition/{exhibitionId:Guid}")] // api/fact-page/{factPageId}/exhibition/{exhibitionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Unlink a factpage from an exhibition")]
    [EndpointDescription("Removes the link between the factpage and the exhibition. The exhibition itself is not deleted.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UnlinkFactPageFromExhibition(Guid factPageId, Guid exhibitionId)
    {
        try
        {
            await unlinkFromExhibition.HandleAsync(new UnlinkFactPageFromExhibitionCommand(factPageId, exhibitionId));

            // 204 No Content, koblingen er fjernet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ConcurrencyException ex)
        {
            // En anden har gemt imellem, så ændringen afvises i stedet for at overskrive deres
            return Conflict(ex.Message);
        }
        catch (DomainException ex)
        {
            // 400 hvis factpage ikke er koblet til udstillingen
            return BadRequest(ex.Message);
        }
    }

    // PUT parent (makes the factpage a subpage)
    [HttpPut("{factPageId:Guid}/parent")] // api/fact-page/{factPageId}/parent
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Make a factpage a subpage of another factpage")]
    [EndpointDescription("Guests choose subpages from the parent factpage. ParentFactPageId null makes it a normal factpage again. Only one level: the parent cannot itself be a subpage, and a factpage with subpages cannot become a subpage.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetFactPageParent(Guid factPageId, FactPageParentRequest request)
    {
        try
        {
            await setParent.HandleAsync(new SetFactPageParentCommand(factPageId, request.ParentFactPageId));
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
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT button on exhibition start page
    [HttpPut("{factPageId:Guid}/exhibition/{exhibitionId:Guid}/button")] // api/fact-page/{factPageId}/exhibition/{exhibitionId}/button
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Set the start page button of a factpage on an exhibition")]
    [EndpointDescription("Chooses which of the exhibition's two fact buttons (Slot 1 or 2) opens the factpage, and the button text. Slot null removes the button. If another factpage on the same exhibition had the button, it loses it. The factpage must be linked to the exhibition.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetFactPageButton(Guid factPageId, Guid exhibitionId, FactPageButtonRequest request)
    {
        try
        {
            await setButton.HandleAsync(new SetFactPageButtonCommand(factPageId, exhibitionId, request.Slot, request.Text));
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
        catch (DomainException ex)
        {
            // 400 fx ikke koblet til udstillingen, ugyldig knap eller manglende tekst
            return BadRequest(ex.Message);
        }
    }

    // PUT published (udgiv eller gør til kladde)
    [HttpPut("{factPageId:Guid}/published")] // api/fact-page/{factPageId}/published
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Publish or unpublish a factpage")]
    [EndpointDescription("IsPublished true shows the factpage to guests. False makes it a draft again, which only a logged-in administrator can see. New factpages start as drafts.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetFactPagePublished(Guid factPageId, PublishRequest request)
    {
        try
        {
            await setPublished.HandleAsync(new SetFactPagePublishedCommand(factPageId, request.IsPublished));
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ConcurrencyException ex)
        {
            // En anden har gemt imellem, så ændringen afvises i stedet for at overskrive deres
            return Conflict(ex.Message);
        }
    }

    // GET draft status (admin)
    [HttpGet("{factPageId:Guid}/draft-status")] // api/fact-page/{factPageId}/draft-status
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Get the draft status of a factpage")]
    [EndpointDescription("IsPublished tells if guests can see the factpage. HasUnpublishedChanges tells if the title or boxes have been edited since it was published (guests still see the published version).")]
    [ProducesResponseType<DraftStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DraftStatusResponse>> GetDraftStatus(Guid factPageId)
    {
        var status = await content.GetDraftStatusAsync(factPageId);
        if (status is null)
            return NotFound();

        return Ok(new DraftStatusResponse(status.IsPublished, status.HasUnpublishedChanges));
    }

    // POST discard changes (admin)
    [HttpPost("{factPageId:Guid}/discard")] // api/fact-page/{factPageId}/discard
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Discard the unpublished changes of a factpage")]
    [EndpointDescription("Sets the title and boxes back to the published version. Only possible if the factpage has been published.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DiscardChanges(Guid factPageId)
    {
        try
        {
            await discardChanges.HandleAsync(new DiscardFactPageChangesCommand(factPageId));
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
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Gæster ser den udgivne udgave. Kladden vises kun, når en administrator beder om den (admin og "Se som gæst")
    private bool ShowDraft =>
        Request.Headers[DraftHeader.Name] == DraftHeader.Value && User.IsInRole(ExhibitionRoles.Administrator);

    // Kun udgivne faktasider, med titlen fra den udgivne udgave
    private static List<FactPageDto> AsPublished(IEnumerable<FactPageDto> list) =>
        list.Where(p => p.IsPublished).Select(p => p with { Title = p.PublishedTitle ?? p.Title }).ToList();
}
