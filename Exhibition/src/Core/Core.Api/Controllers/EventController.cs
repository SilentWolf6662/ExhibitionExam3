using Dapr;
using Microsoft.AspNetCore.Mvc;

namespace Core.Api.Controllers;

using Core.ApplicationLib.Handlers;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.ContractsLib.Events;
using Exhibition.SharedKernelLib.Exceptions;

/// <summary>
/// Modtager events fra andre services via Dapr pub/sub.
/// Ligger på "/events" og ikke under "/api", så YARP-gatewayen ikke sender kald hertil udefra.
/// </summary>
[ApiController]
[Route("events")]
[ApiExplorerSettings(IgnoreApi = true)] // Vises ikke i Scalar, da det ikke er til klienter
public class EventController(IRegisterHighscoresHandler register) : ControllerBase
{
    // Kaldes af Dapr, når QuizService publicerer på "quiz-completed"
    [HttpPost("quiz-completed")]
    [Topic("pubsub", "quiz-completed")]
    public async Task<IActionResult> OnQuizCompleted(QuizCompletedEvent e)
    {
        try
        {
            await register.HandleAsync(new HighscoreRegisterCommand(
                e.PlayerId, e.QuizId, e.CorrectAnswers, e.TotalQuestions, e.CompletedAt));
        }
        catch (DomainException)
        {
            // Ugyldige data (fx flere rigtige end spørgsmål) bliver aldrig gyldige.
            // Svarer OK, så Dapr ikke prøver at levere eventet igen og igen
        }

        return Ok();
    }
}