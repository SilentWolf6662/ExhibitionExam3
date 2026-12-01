namespace Exhibition.Web.ServiceInterfaces
{
    public interface IPlayerService
    {
        // Opretter en spiller til quizzen og returnerer spillerens Id
        Task<Guid> CreatePlayerAsync(Guid quizId);

        // Sender et svar og returnerer om det var rigtigt
        Task<bool> AnswerAsync(Guid playerId, Guid questionId, Guid answerOptionId);

        // Nulstiller spilleren, så quizzen kan tages igen med samme PlayerId
        Task RestartAsync(Guid playerId);
    }
}