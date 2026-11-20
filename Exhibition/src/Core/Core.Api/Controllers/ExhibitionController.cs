using Microsoft.AspNetCore.Mvc;

namespace Core.Api.Controllers;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;
using Shared.Exhibition.ContractsLib.Requests;
using Shared.Exhibition.ContractsLib.Responses;

[ApiController]
[Route("api/exhibition")]
public class ExhibitionController(
    ICreateExhibitionHandler create,
    IUpdateExhibitionHandler update,
    IDeleteExhibitionHandler delete,
    IExhibitionQueries queries) : ControllerBase
{
    // GET api/exhibition/{id}
    [HttpGet("{exhibitionId:Guid}", Name = "GetExhibitionById")]
    [ProducesResponseType<IReadOnlyList<ExhibitionResponse>>(StatusCodes.Status200OK, "application/json", Description = "Returns a exhibition-by-id")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "No exhibition-by-id was found")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while receiving the exhibition-by-id")]
    public async Task<ActionResult<ExhibitionResponse>> GetExhibitionByIdAsync(Guid exhibitionId)
    {
        var exhibition = await queries.GetByIdAsync(exhibitionId);

        if (exhibition is null)
            return NotFound();

        // 200 Udstillingens data i body
        return Ok(exhibition);
    }

    // GET api/exhibition
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ExhibitionResponse>>(StatusCodes.Status200OK, "application/json", Description = "Returns list of all exhibitions")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "No exhibitions was found")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while receiving all exhibitions")]
    public async Task<ActionResult<IReadOnlyList<ExhibitionDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        // 200 Også OK med tom liste, hvis ingen udstillinger findes
        return Ok(list);
    }

    // CREATE
    [HttpPost]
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