using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        return Ok(list);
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

        if (factPage is null)
            return NotFound();

        return Ok(factPage);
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

        // 200 Også OK med tom liste, hvis ingen factpages er koblet til udstillingen
        return Ok(list);
    }

    // POST create factpage
    [HttpPost] // api/fact-page
    [Authorize] // Kun administratorer med gyldig JWT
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
    [Authorize] // Kun administratorer med gyldig JWT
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
    [Authorize] // Kun administratorer med gyldig JWT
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
    [Authorize] // Kun administratorer med gyldig JWT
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
    [Authorize] // Kun administratorer med gyldig JWT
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

    // PUT button on exhibition start page
    [HttpPut("{factPageId:Guid}/exhibition/{exhibitionId:Guid}/button")] // api/fact-page/{factPageId}/exhibition/{exhibitionId}/button
    [Authorize] // Kun administratorer med gyldig JWT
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
}
