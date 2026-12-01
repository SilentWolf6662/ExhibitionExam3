using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IQuizService
    {
        Task <IReadOnlyList<QuizResponse>> GetQuizzesForExhibitionByExIdAsync(Guid exhibitionId);
        Task<QuizResponse?> GetQuizByIdAsync(Guid quizId);
    }
}
