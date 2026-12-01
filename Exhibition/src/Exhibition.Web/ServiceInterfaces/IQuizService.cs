using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IQuizService
    {
        Task <IReadOnlyList<QuizResponse>> GetQuizzesForExhibitionByExIdAsync(Guid exhibitionId);
        Task<QuizResponse?> GetQuizByIdAsync(Guid quizId);

        // Hent en Quiz ud fra titlen i URL'en (se Slug). null hvis ingen passer
        Task<QuizResponse?> GetQuizBySlugAsync(string slug);
    }
}
