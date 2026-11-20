using Exhibition.ContractsLib.Requests;
using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.AspNetCore.Mvc;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;

namespace QuizService.Api.Controllers;

[ApiController]
[Route("api/question")]
public class QuestionController(
    ICreateQuestionHandler create,
    IUpdateQuestionHandler update,
    IDeleteQuestionHandler delete,
    IQuestionQueries queries) : ControllerBase
{
    [HttpGet("{questionId:Guid}", Name = "GetQuestionById")]
    public async Task<ActionResult<QuestionDto>> GetQuestionByIdAsync(Guid questionId)
    {
        var question = await queries.GetQuestionByIdAsync(questionId);

        if (question is null)
            return NotFound();

        return Ok(question);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<QuestionDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }


    [HttpPost]
    public async Task<ActionResult<Guid>> CreateQuestion(QuestionCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new QuestionCreateCommand(request.Context, request.AnswerTexts, request.CorrectAnswerIndex));

            // 201 Created med Location-header til GET api/quiz/{id}
            return CreatedAtRoute("GetQuestionById", new { questionId = id }, id);
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende titel) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{questionId:Guid}")]
    public async Task<IActionResult> UpdateQuestion(Guid questionId, QuestionUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new QuestionUpdateCommand(questionId, request.Context, request.AnswerTexts, request.CorrectAnswerIndex));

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

    [HttpDelete("{questionId:Guid}")]
    public async Task<IActionResult> DeleteQuestion(Guid questionId)
    {
        try
        {
            await delete.HandleAsync(new QuestionDeleteCommand(questionId));

            // 204 No Content, quiz er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
