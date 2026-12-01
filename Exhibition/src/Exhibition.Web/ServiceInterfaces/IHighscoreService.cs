using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IHighscoreService
    {
        Task<IReadOnlyList<HighscoreResponse>> GetTopForQuizAsync(Guid quizId, int count = 10);
    }
}