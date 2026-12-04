using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Exhibition.SharedKernelLib.Security;

namespace FactService.Api.Controllers;

[ApiController]
[Route("api/media-box")]
[Tags("MediaBox")]
public class MediaBoxController(
    ICreateMediaBoxHandler create,
    IUpdateMediaBoxHandler update,
    IDeleteMediaBoxHandler delete,
    IMediaBoxQueries queries,
    IFactPageContentQueries content) : ControllerBase
{
    // GET all mediaboxes
    [HttpGet] // api/media-box
    [EndpointSummary("Get all mediaboxes")]
    [EndpointDescription("Returns a list of all mediaboxes.")]
    [ProducesResponseType<IReadOnlyList<MediaBoxResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MediaBoxResponse>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    // GET mediabox by id
    [HttpGet("{mediaBoxId:Guid}", Name = "GetMediaBoxById")] // api/media-box/{mediaBoxId}
    [EndpointDescription("Returns the mediabox's context and media URL.")]
    [ProducesResponseType<MediaBoxResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MediaBoxResponse>> GetMediaBoxByIdAsync(Guid mediaBoxId)
    {
        var mediaBox = await queries.GetMediaBoxByIdAsync(mediaBoxId);

        if (mediaBox is null)
            return NotFound();
        
        return Ok(mediaBox);
    }

    // GET mediaboxes by fact page id
    // Route tilføjes til fact-page, ikke media-box med "~"
    [HttpGet("~/api/fact-page/{factPageId:Guid}/media-box")] // api/fact-page/{factPageId}/media-box
    [EndpointSummary("Get the mediaboxes of a fact page")]
    [EndpointDescription("Returns the mediaboxes of one fact page. The list is empty if the fact page has no mediaboxes.")]
    [ProducesResponseType<IReadOnlyList<MediaBoxResponse>>(StatusCodes.Status200OK)]
    public async Task <ActionResult<IReadOnlyList<MediaBoxResponse>>> GetByFactPageIdAsync(Guid factPageId)
    {
        // Gæster får den udgivne udgave. Kladden kun når en administrator beder om den (admin og "Se som gæst")
        var showDraft = Request.Headers[DraftHeader.Name] == DraftHeader.Value && User.IsInRole(ExhibitionRoles.Administrator);
        var list = showDraft ? await queries.GetByFactPageIdAsync(factPageId) : await content.GetPublishedMediaBoxesAsync(factPageId) ?? [];

        // Mappes til MediaBoxResponse
        var response = list
            .Select(mb => new MediaBoxResponse(mb.Id, mb.Context, mb.MediaUrl))
            .ToList();

        return Ok(response);
    }

    // POST create mediabox
    // Route tilføjes til fact-page, ikke media-box med "~"
    [HttpPost("~/api/fact-page/{factPageId:Guid}/media-box")] // api/fact-page/{factPageId}/media-box
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Add a mediabox to a fact page")]
    [EndpointDescription("Adds a new mediabox to the fact page. Context is required. Returns the new id and a Location header to the mediabox.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> CreateMediaBox(Guid factPageId, MediaBoxCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(
                new MediaBoxCreateCommand(factPageId, request.Context, request.MediaUrl));

            return CreatedAtRoute("GetMediaBoxById", new { mediaBoxId = id }, id);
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
            return BadRequest(ex.Message);
        }
    }

    // PUT update mediebox
    [HttpPut("{mediaBoxId:Guid}")] // api/medie-box/{mediaBoxId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update a mediaBox")]
    [EndpointDescription("Replaces the title and/or content of an existing mediaBox. The same rules as create apply.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateMediaBox(Guid mediaBoxId, MediaBoxUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new MediaBoxUpdateCommand(mediaBoxId, request.Context, request.MediaUrl));

            // 204 No Content, ændringen er gemt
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
            return BadRequest(ex.Message);
        }
    }

    // DELETE mediebox
    [HttpDelete("{mediaBoxId:Guid}")] // api/media-box/{mediaBox
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete a mediaBox")]
    [EndpointDescription("Deletes a mediaBox by id.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteMediaBox(Guid mediaBoxId)
    {
        try
        {
            await delete.HandleAsync(new MediaBoxDeleteCommand(mediaBoxId));

            // 204 No Content, mediaBoxen er slettet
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
        catch (DomainException ex) { return BadRequest(ex.Message); }
    }
}
