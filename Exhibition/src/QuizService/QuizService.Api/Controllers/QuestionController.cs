using Exhibition.ContractsLib;
using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.Interfaces;
using Exhibition.SharedKernelLib.Security;

namespace QuizService.Api.Controllers;

[ApiController]
[Route("api/question")]
[Tags("Question")]
public class QuestionController(
    ICreateQuestionHandler create,
    IUpdateQuestionHandler update,
    IDeleteQuestionHandler delete,
    IQuestionQueries queries,
    IQuizContentQueries content) : ControllerBase
{
    // GET all questions
    [HttpGet] // api/question
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Svaret indeholder det rigtige svar, så kun administratorer. Gæster bruger api/quiz/{quizId}/question
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Get all Questions")]
    [EndpointDescription("Returns every question. The list is empty if no Questions exist.")]
    [ProducesResponseType<IReadOnlyList<QuestionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuestionResponse>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    // GET question by id
    [HttpGet("{questionId:Guid}", Name = "GetQuestionById")] // api/question/{questionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Svaret indeholder det rigtige svar, så kun administratorer
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Get a question by id")]
    [EndpointDescription("Returns the question text, the explanation and the id of the correct answer option.")]
    [ProducesResponseType<QuestionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuestionResponse>> GetQuestionByIdAsync(Guid questionId)
    {
        var question = await queries.GetQuestionByIdAsync(questionId);

        if (question is null)
            return NotFound();

        return Ok(question);
    }

    // GET questions by quiz id
    // Route tilføjes til quiz, ikke question med "~"
    [HttpGet("~/api/quiz/{quizId:Guid}/question")] // api/quiz/{quizId}/question
    [EndpointSummary("Get the questions of a quiz")]
    [EndpointDescription("Returns the questions and answer options of the published version of a quiz, without the correct answer, so it can be used by visitors. An administrator who sends the X-Show-Draft header gets the draft instead. The list is empty if the quiz is not published.")]
    [ProducesResponseType<IReadOnlyList<QuestionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuestionResponse>>> GetByQuizIdAsync(Guid quizId)
    {
        // Gæster får den udgivne udgave. Kladden kun når en administrator beder om den ("Se som gæst")
        var showDraft = Request.Headers[DraftHeader.Name] == DraftHeader.Value && User.IsInRole(ExhibitionRoles.Administrator);
        var list = showDraft ? await queries.GetByQuizIdAsync(quizId) : await content.GetPublishedQuestionsAsync(quizId) ?? [];

        // Mappes til QuestionResponse, så det rigtige svar (CorrectAnswerId) ikke sendes til browseren
        var response = list
            .Select(q => new QuestionResponse(q.Id, q.Context,
                q.AnswerOptions.Select(a => new AnswerOptionResponse(a.Id, a.QuestionId, a.Context)).ToList()))
            .ToList();

        return Ok(response);
    }

    // GET questions by quiz id WITH the correct answer (admin)
    // Admin-siderne skal kunne se og rette det rigtige svar, så her sendes det med
    [HttpGet("~/api/quiz/{quizId:Guid}/question/admin")] // api/quiz/{quizId}/question/admin
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Svaret indeholder det rigtige svar, så kun administratorer
    [EndpointSummary("Get the questions of a quiz with the correct answer")]
    [EndpointDescription("Returns the questions of one quiz including the explanation and the id of the correct answer option. Requires a logged-in administrator.")]
    [ProducesResponseType<IReadOnlyList<QuestionAdminResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<QuestionAdminResponse>>> GetByQuizIdForAdminAsync(Guid quizId)
    {
        var list = await queries.GetByQuizIdAsync(quizId);

        var response = list
            .Select(q => new QuestionAdminResponse(q.Id, q.Context, q.Explanation, q.CorrectAnswerId,
                q.AnswerOptions.Select(a => new AnswerOptionResponse(a.Id, a.QuestionId, a.Context)).ToList()))
            .ToList();

        return Ok(response);
    }

    // POST create question
    // Route tilføjes til quiz, ikke question med "~"
    [HttpPost("~/api/quiz/{quizId:Guid}/question")] // api/quiz/{quizId}/question
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Add a question to a quiz")]
    [EndpointDescription("Adds a new question to the quiz. Context and a short explanation (max 300 characters, shown to the guest after answering) are required, at least 2 answer texts are needed, and correctAnswerIndex (0-based) must point to one of them. Returns the new id and a Location header to the question.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> CreateQuestion(Guid quizId, QuestionCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(
                new QuestionCreateCommand(quizId, request.Context, request.AnswerTexts, request.CorrectAnswerIndex, request.Explanation));

            return CreatedAtRoute("GetQuestionById", new { questionId = id }, id);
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

    // PUT update question
    [HttpPut("{questionId:Guid}")] // api/question/{questionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update a question")]
    [EndpointDescription("Replaces the text, explanation, answer options and correct answer of an existing question. The same rules as create apply.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateQuestion(Guid questionId, QuestionUpdateRequest request)
    {
        try
        {
            await update.HandleAsync(new QuestionUpdateCommand(questionId, request.Context, request.AnswerTexts, request.CorrectAnswerIndex, request.Explanation));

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

    // DELETE question
    [HttpDelete("{questionId:Guid}")] // api/question/{questionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete a question")]
    [EndpointDescription("Deletes a question by id. Fails with 400 if the quiz would have fewer than 2 Questions.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteQuestion(Guid questionId)
    {
        try
        {
            await delete.HandleAsync(new QuestionDeleteCommand(questionId));

            // 204 No Content, spørgsmålet er slettet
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
        catch (DomainException ex) { return BadRequest(ex.Message); }
    }
}
