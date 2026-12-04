using Exhibition.ContractsLib;
using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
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
[Route("api/quiz")]
[Tags("Quiz")]
public class QuizController(
    ICreateQuizHandler create,
    IUpdateQuizHandler update,
    IDeleteQuizHandler delete,
    ILinkQuizToExhibitionHandler linkToExhibition,
    IUnlinkQuizFromExhibitionHandler unlinkFromExhibition,
    ISetQuizPublishedHandler setPublished,
    IDiscardQuizChangesHandler discardChanges,
    IQuizContentQueries content,
    IQuizQueries queries) : ControllerBase
{
    // GET all quizzes
    [HttpGet] // api/quiz
    [EndpointSummary("Get all quizzes")]
    [EndpointDescription("Returns every quiz. The list is empty if no quizzes exist.")]
    [ProducesResponseType<IReadOnlyList<QuizResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuizResponse>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(ShowDraft ? list : AsPublished(list));
    }

    // GET quiz by id
    [HttpGet("{quizId:Guid}", Name = "GetQuizById")] // api/quiz/{quizId}
    [EndpointSummary("Get a quiz by id")]
    [EndpointDescription("Returns the id, title and linked exhibition ids of a single quiz.")]
    [ProducesResponseType<QuizResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuizResponse>> GetQuizByIdAsync(Guid quizId)
    {
        var quiz = await queries.GetQuizByIdAsync(quizId);

        // En kladde findes ikke for gæster
        if (quiz is null || (!quiz.IsPublished && !ShowDraft))
            return NotFound();

        return Ok(ShowDraft ? quiz : AsPublished([quiz])[0]);
    }

    // GET quizzes by exhibition id
    [HttpGet("exhibition/{exhibitionId:Guid}")] // api/quiz/exhibition/{exhibitionId}
    [EndpointSummary("Get quizzes for an exhibition")]
    [EndpointDescription("Returns every quiz linked to the exhibition. The list is empty if none are linked.")]
    [ProducesResponseType<IReadOnlyList<QuizResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<QuizResponse>>> GetQuizzesByExhibitionIdAsync(Guid exhibitionId)
    {
        var list = await queries.GetQuizzesByExhibitionIdAsync(exhibitionId);

        if (list is null)
            return NotFound();

        if (!ShowDraft)
            list = AsPublished(list);

        // 200 Også OK med tom liste, hvis ingen quizzer er koblet til udstillingen
        return Ok(list);
    }

    // POST create quiz
    [HttpPost] // api/quiz
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Create a quiz")]
    [EndpointDescription("Creates a new quiz with at least 2 Questions. Title is required. Returns the new id and a Location header to the quiz.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> CreateQuiz(QuizCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new QuizCreateCommand(
                request.Title,
                (request.Questions ?? []).Select(q => new NewQuestionDto(q.Context, q.AnswerTexts, q.CorrectAnswerIndex, q.Explanation))));

            // 201 Created med Location-header til GET api/quiz/{id}
            return CreatedAtRoute("GetQuizById", new { quizId = id }, id);
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx manglende titel eller færre end 2 spørgsmål) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    // PUT update quiz
    [HttpPut("{quizId:Guid}")] // api/quiz/{quizId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Update a quiz")]
    [EndpointDescription("Changes the title of an existing quiz. Title is required.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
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

    // DELETE quiz
    [HttpDelete("{quizId:Guid}")] // api/quiz/{quizId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Delete a quiz")]
    [EndpointDescription("Deletes a quiz by id. Its Questions are deleted too.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteQuiz(Guid quizId)
    {
        try
        {
            await delete.HandleAsync(new QuizDeleteCommand(quizId));

            // 204 No Content, quizzen er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST link quiz to exhibition
    [HttpPost("{quizId:Guid}/exhibition/{exhibitionId:Guid}")] // api/quiz/{quizId}/exhibition/{exhibitionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Link a quiz to an exhibition")]
    [EndpointDescription("Adds the exhibition to the quiz. A quiz can be linked to several exhibitions, but only once to each.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> LinkQuizToExhibition(Guid quizId, Guid exhibitionId)
    {
        try
        {
            await linkToExhibition.HandleAsync(new LinkQuizToExhibitionCommand(quizId, exhibitionId));

            // 204 No Content, koblingen er gemt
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
            // 400 fx hvis quizzen allerede er koblet til udstillingen
            return BadRequest(ex.Message);
        }
    }

    // DELETE unlink quiz from exhibition
    [HttpDelete("{quizId:Guid}/exhibition/{exhibitionId:Guid}")] // api/quiz/{quizId}/exhibition/{exhibitionId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Unlink a quiz from an exhibition")]
    [EndpointDescription("Removes the link between the quiz and the exhibition. The exhibition itself is not deleted.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UnlinkQuizFromExhibition(Guid quizId, Guid exhibitionId)
    {
        try
        {
            await unlinkFromExhibition.HandleAsync(new UnlinkQuizFromExhibitionCommand(quizId, exhibitionId));

            // 204 No Content, koblingen er fjernet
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
            // 400 hvis quizzen ikke er koblet til udstillingen
            return BadRequest(ex.Message);
        }
    }

    // PUT published (udgiv eller gør til kladde)
    [HttpPut("{quizId:Guid}/published")] // api/quiz/{quizId}/published
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Publish or unpublish a quiz")]
    [EndpointDescription("IsPublished true shows the quiz to guests. False makes it a draft again, which only a logged-in administrator can see. New quizzes start as drafts.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetQuizPublished(Guid quizId, PublishRequest request)
    {
        try
        {
            await setPublished.HandleAsync(new SetQuizPublishedCommand(quizId, request.IsPublished));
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
    }

    // GET draft status (admin)
    [HttpGet("{quizId:Guid}/draft-status")] // api/quiz/{quizId}/draft-status
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Get the draft status of a quiz")]
    [EndpointDescription("IsPublished tells if guests can see the quiz. HasUnpublishedChanges tells if the quiz has been edited since it was published (guests still see the published version).")]
    [ProducesResponseType<DraftStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DraftStatusResponse>> GetDraftStatus(Guid quizId)
    {
        var status = await content.GetDraftStatusAsync(quizId);
        if (status is null)
            return NotFound();

        return Ok(new DraftStatusResponse(status.IsPublished, status.HasUnpublishedChanges));
    }

    // POST discard changes (admin)
    [HttpPost("{quizId:Guid}/discard")] // api/quiz/{quizId}/discard
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Discard the unpublished changes of a quiz")]
    [EndpointDescription("Sets the title and questions back to the published version. Only possible if the quiz has been published.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DiscardChanges(Guid quizId)
    {
        try
        {
            await discardChanges.HandleAsync(new DiscardQuizChangesCommand(quizId));
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ConcurrencyException ex)
        {
            return Conflict(ex.Message);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Gæster ser den udgivne udgave. Kladden vises kun, når en administrator beder om den (admin og "Se som gæst")
    private bool ShowDraft =>
        Request.Headers[DraftHeader.Name] == DraftHeader.Value && User.IsInRole(ExhibitionRoles.Administrator);

    // Kun udgivne quizzer, med titlen fra den udgivne udgave
    private static List<QuizDto> AsPublished(IEnumerable<QuizDto> list) =>
        list.Where(q => q.IsPublished).Select(q => q with { Title = q.PublishedTitle ?? q.Title }).ToList();
}
