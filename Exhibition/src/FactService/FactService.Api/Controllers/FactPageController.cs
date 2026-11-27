using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mysqlx.Crud;

namespace FactService.Api.Controllers;

[Route("api/fact-page/[controller]")]
[ApiController]
[Tags("Fact-Page")]
public class FactPageController(
    ICreateFactPageHandler create,
    IUpdateFactPageHandler update,
    IDeleteFactPageHandler delete,
    IFactPageQueries queries
    ) : ControllerBase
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
                request.Title
                //(request.Questions ?? []).Select(q => new NewQuestionDto(q.Context, q.AnswerTexts, q.CorrectAnswerIndex))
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
}
