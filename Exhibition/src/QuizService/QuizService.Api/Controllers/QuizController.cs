using Exhibition.ContractsLib.Requests;
using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.AspNetCore.Mvc;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using Shared.Exhibition.ContractsLib.Requests;

namespace QuizService.Api.Controllers;

[ApiController]
[Route("api/quiz")]
public class QuizController(
    ICreateQuizHandler create,
    IUpdateQuizHandler update,
    IDeleteQuizHandler delete,
    IQuizQueries queries) : ControllerBase
{
    [HttpGet("{quizId:Guid}", Name = "GetQuizById")]
    public async Task<ActionResult<QuizDto>> GetQuizByIdAsync(Guid quizId)
    {
        var quiz = await queries.GetQuizByIdAsync(quizId);

        if (quiz is null)
            return NotFound();

        return Ok(quiz);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<QuizDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }


    [HttpPost]
    public async Task<ActionResult<Guid>> CreateQuiz(QuizCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new QuizCreateCommand(request.Title));

            // 201 Created med Location-header til GET api/quiz/{id}
            return CreatedAtRoute("GetQuizById", new { quizId = id }, id);
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende titel) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{quizId:Guid}")]
    public async Task<IActionResult> UpdateQuiz(Guid quizId, QuizUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new QuizUpdateCommand(quizId, request.Title));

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

    [HttpDelete("{quizId:Guid}")]
    public async Task<IActionResult> DeleteQuiz(Guid quizId)
    {
        try
        {
            await delete.HandleAsync(new QuizDeleteCommand(quizId));

            // 204 No Content, quiz er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
