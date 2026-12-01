using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IHighscoreService
    {
        Task<IReadOnlyList<HighscoreResponse>> GetTopForQuizAsync(Guid quizId, int count = 10);

        // Spillerens bedste resultat. null hvis spilleren ikke har gennemført quizzen
        Task<HighscoreResponse?> GetForPlayerAsync(Guid playerId);
    }
}