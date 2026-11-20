using Microsoft.AspNetCore.Mvc;

namespace Core.Api.Controllers;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;
using Shared.Exhibition.ContractsLib.Requests;

[ApiController]
[Route("api/exhibition")]
[Tags("Exhibition")]
public class ExhibitionController(
    ICreateExhibitionHandler create,
    IUpdateExhibitionHandler update,
    IDeleteExhibitionHandler delete,
    IExhibitionQueries queries) : ControllerBase
{
    // READ
    [HttpGet("{exhibitionId:Guid}", Name = "GetExhibitionById")]
    [EndpointSummary("Get an exhibiton by id")]
    [EndpointDescription("Returns the title and description of a single exhibition.")]
    [ProducesResponseType<ExhibitionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExhibitionDto>> GetExhibitionByIdAsync(Guid exhibitionId)
    {
        var exhibition = await queries.GetExhibitionByIdAsync(exhibitionId);

        if (exhibition is null)
            return NotFound();

        // 200 Udstillingens data i body
        return Ok(exhibition);
    }

    [HttpGet]
    [EndpointSummary("Get all exhibitions")]
    [EndpointDescription("Returns every exhibition. The list is empty if no exhibitions exist.")]
    [ProducesResponseType<IReadOnlyList<ExhibitionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExhibitionDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        // 200 Også OK med tom liste, hvis ingen udstillinger findes
        return Ok(list);
    }

    // CREATE
    [HttpPost]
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

    // UPDATE
    [HttpPut("{exhibitionId:Guid}")]
    [EndpointSummary("Update an exhibition")]
    [EndpointDescription("Changes the title and description of an existing exhibition. Title is required.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE
    [HttpDelete("{exhibitionId:Guid}")]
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
}