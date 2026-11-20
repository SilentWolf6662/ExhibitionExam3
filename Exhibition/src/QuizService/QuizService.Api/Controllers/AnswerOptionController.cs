using Exhibition.ContractsLib.Requests;
using Exhibition.SharedKernelLib.Exceptions;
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
    public async Task<ActionResult<AnswerOptionDto>> GetAnswerOptionByIdAsync(Guid answerOptionId)
    {
        var answerOption = await queries.GetAnswerOptionByIdAsync(answerOptionId);

        if (answerOption is null)
            return NotFound();

        return Ok(answerOption);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AnswerOptionDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }


    [HttpPost]
    public async Task<ActionResult<Guid>> CreateAnswerOption(AnswerOptionCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new AnswerOptionCreateCommand(request.Context));

            // 201 Created med Location-header til GET api/answeroption/{id}
            return CreatedAtRoute("GetAnswerOptionById", new { answerOptionId = id }, id);
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende context) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{answerOptionId:Guid}")]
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
    [EndpointSummary("Delete a AnswerOption")]
    [EndpointDescription("Deletes a AnswerOption by id.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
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
    }
}

