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
public class ExhibitionController(
    ICreateExhibitionHandler create,
    IUpdateExhibitionHandler update,
    IDeleteExhibitionHandler delete,
    IExhibitionQueries queries) : ControllerBase
{
    // READ
    [HttpGet("{exhibitionId:Guid}", Name = "GetExhibitionById")]
    public async Task<ActionResult<ExhibitionDto>> GetExhibitionByIdAsync(Guid exhibitionId)
    {
        var exhibition = await queries.GetExhibitionByIdAsync(exhibitionId);

        if (exhibition is null)
            return NotFound();

        // 200 Udstillingens data i body
        return Ok(exhibition);
    }

    [HttpGet]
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
            await update.HandleAsync(new ExhibitionUpdateCommand(exhibitionId, request.title, request.description));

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