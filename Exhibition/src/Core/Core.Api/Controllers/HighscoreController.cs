using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.Api.Controllers;

using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Exhibition.SharedKernelLib.Security;

[ApiController]
[Route("api/highscore")]
[Tags("Highscore")]
public class HighscoreController(
    IResetHighscoresHandler reset,
    IHighscoreQueries queries) : ControllerBase
{
    // GET top 10 quiz highscores
    [HttpGet("quiz/{quizId:Guid}")] // api/highscore/quiz/{quizId}?count=10
    [EndpointSummary("Get the top highscores for a quiz")]
    [EndpointDescription("Returns the best results for the quiz, best first. Count is 10 by default (max 100). The list is empty if nobody has finished the quiz yet.")]
    [ProducesResponseType<IReadOnlyList<HighscoreDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<HighscoreDto>>> GetTopForQuiz(Guid quizId, int count = 10)
    {
        // Undgår at nogen beder om hele tabellen på én gang
        count = Math.Clamp(count, 1, 100);

        var list = await queries.GetTopForQuizAsync(quizId, count);

        // 200 Også OK med tom liste, hvis ingen har gennemført quizzen endnu
        return Ok(list);
    }

    // GET a player's highscore
    [HttpGet("{playerId:Guid}")] // api/highscore/{playerId}
    [EndpointSummary("Get a player's highscore")]
    [EndpointDescription("Returns the best result for the player. 404 if the player has not finished a quiz yet.")]
    [ProducesResponseType<HighscoreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HighscoreDto>> GetByPlayerId(Guid playerId)
    {
        var highscore = await queries.GetByIdAsync(playerId);

        if (highscore is null)
            return NotFound();

        return Ok(highscore);
    }

    // GET a player's result compared with all guests
    [HttpGet("{playerId:Guid}/comparison")] // api/highscore/{playerId}/comparison
    [EndpointSummary("Compare a player's result with all guests")]
    [EndpointDescription("Returns how many guests have taken the same quiz, the percentage of the other guests the player did better than, and the average score in percent. 404 if the player has not finished a quiz yet.")]
    [ProducesResponseType<HighscoreComparisonDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HighscoreComparisonDto>> GetComparison(Guid playerId)
    {
        var comparison = await queries.GetComparisonAsync(playerId);

        if (comparison is null)
            return NotFound();

        return Ok(comparison);
    }

    // DELETE a quiz's highscores
    [HttpDelete("quiz/{quizId:Guid}")] // api/highscore/quiz/{quizId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Reset the highscores for a quiz")]
    [EndpointDescription("Deletes every highscore for the quiz. Also succeeds if the list is already empty.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ResetForQuiz(Guid quizId)
    {
        await reset.HandleAsync(new HighscoreResetCommand(quizId));

        // 204 No Content, listen er tom
        return NoContent();
    }
}