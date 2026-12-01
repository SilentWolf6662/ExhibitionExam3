using Exhibition.ContractsLib.Requests;
using Exhibition.SharedKernelLib.Exceptions;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactService.Api.Controllers;

[ApiController]
[Route("api/fact-box")]
[Tags("FactBox")]
public class FactBoxController(
    ICreateFactBoxHandler create,
    IUpdateFactBoxHandler update,
    IDeleteFactBoxHandler delete,
    IFactBoxQueries queries) : ControllerBase
{
    [HttpGet("{factBoxId:Guid}", Name = "GetFactBoxById")]
    [EndpointSummary("Get a factbox by id")]
    [EndpointDescription("Returns the factbox's title and content.")]
    [ProducesResponseType<FactBoxDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FactBoxDto>> GetFactBoxByIdAsync(Guid factBoxId)
    {
        var factBox = await queries.GetFactBoxByIdAsync(factBoxId);

        if (factBox is null)
            return NotFound();

        return Ok(factBox);
    }

    [HttpGet]
    [EndpointSummary("Get all FactBoxes")]
    [EndpointDescription("Returns every factbox. The list is empty if no FactBoxes exist.")]
    [ProducesResponseType<IReadOnlyList<FactBoxDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FactBoxDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    [HttpPost("~/api/fact-page/{factPageId:Guid}/fact-box")] // Route tilføjes til fact-page, ikke fact-box med "~"
    [Authorize] // Kun administratorer med gyldig JWT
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
                new FactBoxCreateCommand(factPageId, request.Title, request.Context));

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
}
