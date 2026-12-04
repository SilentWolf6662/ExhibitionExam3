using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.Api.Controllers;

using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Core.FacadeLib.Queries.Interfaces;
using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.Security;

[ApiController]
[Route("api/exhibition")]
[Tags("Exhibition")]
public class ExhibitionController(
    ICreateExhibitionHandler create,
    IUpdateExhibitionHandler update,
    IChangeExhibitionThemeHandler changeTheme,
    IDeleteExhibitionHandler delete,
    IExhibitionQueries queries) : ControllerBase
{
    // GET all exhibitions
    [HttpGet] // api/exhibition
    [EndpointSummary("Get all exhibitions")]
    [EndpointDescription("Returns every exhibition. The list is empty if no exhibitions exist.")]
    [ProducesResponseType<IReadOnlyList<ExhibitionResponse>>(StatusCodes.Status200OK, "application/json", Description = "Returns list of all exhibitions")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "No exhibitions was found")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while receiving all exhibitions")]
    public async Task<ActionResult<IReadOnlyList<ExhibitionResponse>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        // 200 Også OK med tom liste, hvis ingen udstillinger findes
        return Ok(list);
    }

    // GET exhibition by id
    [HttpGet("{exhibitionId:Guid}", Name = "GetExhibitionById")] // api/exhibition/{exhibitionId}
    [EndpointSummary("Get an exhibiton by id")]
    [EndpointDescription("Returns the title and description of a single exhibition.")]
    [ProducesResponseType<ExhibitionResponse>(StatusCodes.Status200OK, Description = "Returns a exhibition-by-id")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "No exhibition-by-id was found")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while receiving the exhibition-by-id")]
    public async Task<ActionResult<ExhibitionResponse>> GetByIdAsync(Guid exhibitionId)
    {
        var exhibition = await queries.GetByIdAsync(exhibitionId);

        if (exhibition is null)
            return NotFound();

        // 200 Udstillingens data i body
        return Ok(exhibition);
    }

    // CREATE exhibition
    [HttpPost] // api/exhibition
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Create an exhibition")]
    [EndpointDescription("Creates a new exhibition. Title is required, description is optional. Returns the new id and a Location header to the exhibition.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> CreateExhibition(ExhibitionCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new ExhibitionCreateCommand(request.Title, request.Description));

            // 201 Created med Location-header til GET api/exhibition/{id}
            return CreatedAtRoute("GetExhibitionById", new { exhibitionId = id }, id);
        }
        catch (DomainException ex)
        {
            // 400 Kun brud på domæneregler (fx manglende titel) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    // UPDATE exhibition
    [HttpPut("{exhibitionId:Guid}")] // api/exhibition/{exhibitionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update an exhibition")]
    [EndpointDescription("Changes the title and description of an existing exhibition. Title is required.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateExhibition(Guid exhibitionId, ExhibitionUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new ExhibitionUpdateCommand(exhibitionId, request.Title, request.Description));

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

    // DELETE exhibition
    [HttpDelete("{exhibitionId:Guid}")] // api/exhibition/{exhibitionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete an exhibition")]
    [EndpointDescription("Deletes an exhibition by id.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteExhibition(Guid exhibitionId)
    {
        try
        {
            await delete.HandleAsync(new ExhibitionDeleteCommand(exhibitionId));

            // 204 No Content, udstillingen er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // PUT theme
    [HttpPut("{exhibitionId:Guid}/theme")] // api/exhibition/{exhibitionId}/theme
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [EndpointSummary("Change the colour theme of an exhibition")]
    [EndpointDescription("Sets the colour theme the kiosk uses for the exhibition (e.g. \"skov\" or \"hav\"). Lowercase letters, digits and hyphens, max 30 characters. Empty means the default theme.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeTheme(Guid exhibitionId, ExhibitionThemeRequest request)
    {
        try
        {
            await changeTheme.HandleAsync(new ExhibitionThemeCommand(exhibitionId, request.Theme));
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
}
