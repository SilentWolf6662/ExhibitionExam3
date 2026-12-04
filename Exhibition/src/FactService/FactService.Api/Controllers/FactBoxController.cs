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
[Route("api/fact-box")]
[Tags("FactBox")]
public class FactBoxController(
    ICreateFactBoxHandler create,
    IUpdateFactBoxHandler update,
    IDeleteFactBoxHandler delete,
    IFactBoxQueries queries,
    IFactPageContentQueries content) : ControllerBase
{
    // GET all factboxes
    [HttpGet] // api/fact-box
    [EndpointSummary("Get all FactBoxes")]
    [EndpointDescription("Returns every factbox. The list is empty if no FactBoxes exist.")]
    [ProducesResponseType<IReadOnlyList<FactBoxResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FactBoxResponse>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    // GET factbox by id
    [HttpGet("{factBoxId:Guid}", Name = "GetFactBoxById")] // api/fact-box/{factBoxId}
    [EndpointSummary("Get a factbox by id")]
    [EndpointDescription("Returns the factbox's title and content.")]
    [ProducesResponseType<FactBoxResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FactBoxResponse>> GetFactBoxByIdAsync(Guid factBoxId)
    {
        var factBox = await queries.GetFactBoxByIdAsync(factBoxId);

        if (factBox is null)
            return NotFound();

        return Ok(factBox);
    }

    // GET factboxes by fact page id
    // Route tilføjes til fact-page, ikke fact-box med "~"
    [HttpGet("~/api/fact-page/{factPageId:Guid}/fact-box")] // api/fact-page/{factPageId}/fact-box
    [EndpointSummary("Get the factboxes of a fact page")]
    [EndpointDescription("Returns the factboxes of one fact page. The list is empty if the fact page has no factboxes.")]
    [ProducesResponseType<IReadOnlyList<FactBoxResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FactBoxResponse>>> GetByFactPageIdAsync(Guid factPageId)
    {
        // Gæster får den udgivne udgave. Kladden kun når en administrator beder om den (admin og "Se som gæst")
        var showDraft = Request.Headers[DraftHeader.Name] == DraftHeader.Value && User.IsInRole(ExhibitionRoles.Administrator);
        var list = showDraft ? await queries.GetByFactPageIdAsync(factPageId) : await content.GetPublishedFactBoxesAsync(factPageId) ?? [];
        
        // Mappes til FactBoxResponse
        var response = list
            .Select(fb => new FactBoxResponse(fb.Id, fb.Title, fb.Content))
            .ToList();

        return Ok(response);
    }

    // POST create factbox
    // Route tilføjes til fact-page, ikke fact-box med "~"
    [HttpPost("~/api/fact-page/{factPageId:Guid}/fact-box")] // api/fact-page/{factPageId}/fact-box
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Add a factbox to a fact page")]
    [EndpointDescription("Adds a new factbox to the fact page. Context is required. Returns the new id and a Location header to the factbox.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> CreateFactBox(Guid factPageId, FactBoxCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(
                new FactBoxCreateCommand(factPageId, request.Title, request.Content));

            return CreatedAtRoute("GetFactBoxById", new { factBoxId = id }, id);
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

    // PUT update factbox
    [HttpPut("{factBoxId:Guid}")] // api/fact-box/{factBoxId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update a factbox")]
    [EndpointDescription("Replaces the title and/or content of an existing factbox. The same rules as create apply.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateFactBox(Guid factBoxId, FactBoxUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new FactBoxUpdateCommand(factBoxId, request.Title, request.Content));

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

    // DELETE factbox
    [HttpDelete("{factBoxId:Guid}")] // api/fact-box/{factBoxId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete a factbox")]
    [EndpointDescription("Deletes a factbox by id.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteFactBox(Guid factBoxId)
    {
        try
        {
            await delete.HandleAsync(new FactBoxDeleteCommand(factBoxId));

            // 204 No Content, factboxen er slettet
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
