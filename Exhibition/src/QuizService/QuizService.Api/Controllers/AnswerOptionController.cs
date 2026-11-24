using Exhibition.ContractsLib.Requests;
using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;

namespace QuizService.Api.Controllers;

[ApiController]
[Route("api/answeroption")]
public class AnswerOptionController(
    ICreateAnswerOptionHandler create,
    IUpdateAnswerOptionHandler update,
    IDeleteAnswerOptionHandler delete,
    IAnswerOptionQueries queries) : ControllerBase
{
    [HttpGet("{answerOptionId:Guid}", Name = "GetAnswerOptionById")]
    [EndpointSummary("Get a answeroption by id")]
    [EndpointDescription("Returns the answeroption context and the id.")]
    [ProducesResponseType<AnswerOptionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AnswerOptionDto>> GetAnswerOptionByIdAsync(Guid answerOptionId)
    {
        var answerOption = await queries.GetAnswerOptionByIdAsync(answerOptionId);

        if (answerOption is null)
            return NotFound();

        return Ok(answerOption);
    }

    [HttpGet]
    [EndpointSummary("Get all answeroptions")]
    [EndpointDescription("Returns every answeroption. The list is empty if no answeroptions exist.")]
    [ProducesResponseType<IReadOnlyList<AnswerOptionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AnswerOptionDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    [HttpPost]
    [Authorize] // Kun administratorer med gyldig JWT
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Create an answeroption")]
    [EndpointDescription("Adds a new answeroption to a question. QuestionId and context are required. Returns the new id to the answeroption.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Guid>> CreateAnswerOption(AnswerOptionCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new AnswerOptionCreateCommand(request.QuestionId, request.Context));

            // 201 Created med Location-header til GET api/answeroption/{id}
            return CreatedAtRoute("GetAnswerOptionById", new { answerOptionId = id }, id);
        }
        catch (NotFoundException)
        {
            // 404 Spørgsmålet findes ikke
            return NotFound();
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende context) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{answerOptionId:Guid}")]
    [Authorize] // Kun administratorer med gyldig JWT
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update a AnswerOption")]
    [EndpointDescription("Replaces the text of an existing AnswerOption. The same rules as create apply. The change shows up in every Questions that uses the AnswerOption.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAnswerOption(Guid answerOptionId, AnswerOptionUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new AnswerOptionUpdateCommand(answerOptionId, request.Context));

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

    [HttpDelete("{answerOptionId:Guid}")]
    [Authorize] // Kun administratorer med gyldig JWT
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete a AnswerOption")]
    [EndpointDescription("Deletes a AnswerOption by id. The correct answer cannot be deleted, and a question must keep at least 2 answeroptions.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAnswerOption(Guid answerOptionId)
    {
        try
        {
            await delete.HandleAsync(new AnswerOptionDeleteCommand(answerOptionId));

            // 204 No Content, svarmulighed er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (DomainException ex)
        {
            // 400 fx hvis det er det rigtige svar
            return BadRequest(ex.Message);
        }
    }
}

