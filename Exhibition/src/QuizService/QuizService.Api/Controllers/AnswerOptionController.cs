using Exhibition.ContractsLib.Requests;
using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using Exhibition.SharedKernelLib.Security;

namespace QuizService.Api.Controllers;

[ApiController]
[Route("api/answeroption")]
public class AnswerOptionController(
    ICreateAnswerOptionHandler create,
    IUpdateAnswerOptionHandler update,
    IDeleteAnswerOptionHandler delete,
    IAnswerOptionQueries queries) : ControllerBase
{
    // GET answer option by id
    [HttpGet("{answerOptionId:Guid}", Name = "GetAnswerOptionById")] // api/answeroption/{answerOptionId}
    [EndpointSummary("Get an answer option by id")]
    [EndpointDescription("Returns the answer option text and id.")]
    [ProducesResponseType<AnswerOptionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AnswerOptionDto>> GetAnswerOptionByIdAsync(Guid answerOptionId)
    {
        var answerOption = await queries.GetAnswerOptionByIdAsync(answerOptionId);

        if (answerOption is null)
            return NotFound();

        return Ok(answerOption);
    }

    // GET answer options by question id
    [HttpGet] // api/answeroption
    [EndpointSummary("Get all answer options")]
    [EndpointDescription("Returns every answer option. The list is empty if none exist.")]
    [ProducesResponseType<IReadOnlyList<AnswerOptionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AnswerOptionDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    // GET answer options by question id
    [HttpPost] // api/answeroption
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Create an answer option")]
    [EndpointDescription("Adds a new answer option to a question. QuestionId and context are required. Returns the new id and a Location header to the answer option.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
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
        catch (ConcurrencyException ex)
        {
            // En anden har gemt imellem, så ændringen afvises i stedet for at overskrive deres
            return Conflict(ex.Message);
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende context) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    // PUT update answer option
    [HttpPut("{answerOptionId:Guid}")] // api/answeroption/{answerOptionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update an answer option")]
    [EndpointDescription("Replaces the text of an existing AnswerOption. The same rules as create apply.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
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

    // DELETE answer option
    [HttpDelete("{answerOptionId:Guid}")] // api/answeroption/{answerOptionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete an answer option")]
    [EndpointDescription("Deletes an answer option by id. The correct answer cannot be deleted, and a question must keep at least 2 answer options.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAnswerOption(Guid answerOptionId)
    {
        try
        {
            await delete.HandleAsync(new AnswerOptionDeleteCommand(answerOptionId));

            // 204 No Content, svarmuligheden er slettet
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
            // 400 fx hvis det er det rigtige svar
            return BadRequest(ex.Message);
        }
    }
}

