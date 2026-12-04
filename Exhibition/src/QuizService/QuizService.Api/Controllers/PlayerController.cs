using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;

namespace QuizService.Api.Controllers;

[ApiController]
[Route("api/player")]
[Tags("Player")]
public class PlayerController(
    ICreatePlayerHandler create,
    ICreatePlayerAnswerHandler answer,
    IRestartPlayerHandler restart,
    IDeletePlayerHandler delete,
    IPlayerQueries queries) : ControllerBase
{
    // GET player by id
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Kun til admin. Gæster bruger kun opret, svar og start forfra
    [HttpGet("{playerId:Guid}", Name = "GetPlayerById")] // api/player/{playerId}
    [EndpointSummary("Get a player by id")]
    [EndpointDescription("Returns the player id and quizId. Requires a logged-in administrator.")]
    [ProducesResponseType<PlayerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlayerDto>> GetPlayerByIdAsync(Guid playerId)
    {
        var player = await queries.GetPlayerByIdAsync(playerId);

        if (player is null)
            return NotFound();

        return Ok(player);
    }

    // GET all players
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Kun til admin. Gæster bruger kun opret, svar og start forfra
    [HttpGet] // api/player
    [EndpointSummary("Get all players")]
    [EndpointDescription("Returns every player. Requires a logged-in administrator, so guests cannot find other players. The list is empty if no players exist.")]
    [ProducesResponseType<IReadOnlyList<PlayerDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PlayerDto>>> GetAllAsync()
    {
        var list = await queries.GetAllAsync();

        return Ok(list);
    }

    // POST create player
    [HttpPost] // api/player
    [EndpointSummary("Create a player")]
    [EndpointDescription("Creates a new player. QuizId is required.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Guid>> CreatePlayer(PlayerCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new PlayerCreateCommand(request.QuizId, request.IsPreview));

            // 201 Created med Location-header til GET api/player/{id}
            return CreatedAtRoute("GetPlayerById", new { playerId = id }, id);
        }
        catch (NotFoundException)
        {
            // Quizzen findes ikke
            return NotFound();
        }
        catch (DomainException ex)
        {
            // Kun brud på domæneregler (fx en quiz uden spørgsmål) er klientens fejl
            return BadRequest(ex.Message);
        }
    }

    // POST answer question
    [HttpPost("{playerId:Guid}/answers")] // api/player/{playerId}/answers
    [EndpointSummary("Answer a question")]
    [EndpointDescription("Saves the player's answer to a question in the quiz. Returns whether the answer was correct and the question's short explanation. The correct answer itself is not returned.")]
    [ProducesResponseType<AnswerResultResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<string>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnswerResultResponse>> AnswerQuestion(Guid playerId, PlayerAnswerCreateRequest request)
    {
        try
        {
            var result = await answer.HandleAsync(
                new PlayerAnswerCreateCommand(playerId, request.QuestionId, request.AnswerOptionId));

            // 200 OK med rigtigt/forkert og forklaringen, så skærmen kan vise feedback med det samme
            return Ok(new AnswerResultResponse(result.IsCorrect, result.Explanation));
        }
        catch (NotFoundException)
        {
            // Spilleren eller quizzen findes ikke
            return NotFound();
        }
        catch (ConcurrencyException ex)
        {
            // En anden har gemt imellem, så ændringen afvises i stedet for at overskrive deres
            return Conflict(ex.Message);
        }
        catch (DomainException ex)
        {
            // Brud på reglerne, fx allerede besvaret eller quizzen er afsluttet, eller spørgsmålet hører ikke til quizzen
            return BadRequest(ex.Message);
        }
    }

    // POST restart quiz
    [HttpPost("{playerId:Guid}/restart")] // api/player/{playerId}/restart
    [EndpointSummary("Restart a quiz")]
    [EndpointDescription("Lets the player try the quiz again with the same player number. Only possible after the quiz is finished. The highscore is kept until a better result is achieved.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestartPlayer(Guid playerId)
    {
        try
        {
            await restart.HandleAsync(new PlayerRestartCommand(playerId));

            // 204 No Content, spilleren kan starte forfra
            return NoContent();
        }
        catch (NotFoundException)
        {
            // Spilleren eller quizzen findes ikke
            return NotFound();
        }
        catch (DomainException ex)
        {
            // Fx hvis quizzen ikke er gennemført endnu
            return BadRequest(ex.Message);
        }
    }

    // DELETE player
    [Authorize(Roles = ExhibitionRoles.Administrator)] // Kun til admin. Gæster bruger kun opret, svar og start forfra
    [HttpDelete("{playerId:Guid}")] // api/player/{playerId}
    [EndpointSummary("Delete a player")]
    [EndpointDescription("Deletes a player by id. Requires a logged-in administrator.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePlayer(Guid playerId)
    {
        try
        {
            await delete.HandleAsync(new PlayerDeleteCommand(playerId));

            // 204 No Content, spilleren er slettet
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
