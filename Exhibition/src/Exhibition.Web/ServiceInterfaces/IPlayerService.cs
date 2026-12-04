using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IPlayerService
    {
        // Opretter en spiller til quizzen og returnerer spillerens Id
        // isPreview: forhåndsvisning fra admin-siden, så resultatet ikke kommer på highscoren
        Task<Guid> CreatePlayerAsync(Guid quizId, bool isPreview = false);

        // Sender et svar og returnerer om det var rigtigt, og forklaringen gæsten skal se
        Task<AnswerResultResponse> AnswerAsync(Guid playerId, Guid questionId, Guid answerOptionId);

        // Nulstiller spilleren, så quizzen kan tages igen med samme PlayerId
        Task RestartAsync(Guid playerId);
    }
}