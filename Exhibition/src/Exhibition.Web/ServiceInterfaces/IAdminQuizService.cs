using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    // Quizzer, spørgsmål og highscore på admin-siderne
    public interface IAdminQuizService
    {
        // ---------- Quiz ----------
        Task<IReadOnlyList<QuizResponse>> GetAllQuizzesAsync();
        Task<Guid> CreateQuizAsync(QuizCreateRequest request);
        Task UpdateQuizAsync(Guid quizId, string title);
        Task DeleteQuizAsync(Guid quizId);

        // Viser/skjuler quizzen på en udstilling
        Task LinkToExhibitionAsync(Guid quizId, Guid exhibitionId);
        Task UnlinkFromExhibitionAsync(Guid quizId, Guid exhibitionId);

        // true = udgiv (gæsterne ser den), false = gør til kladde
        Task SetPublishedAsync(Guid quizId, bool isPublished);
        Task<DraftStatusResponse> GetDraftStatusAsync(Guid quizId);

        // Kasserer de ikke udgivne ændringer (titel og indhold bliver som den udgivne udgave)
        Task DiscardChangesAsync(Guid quizId);

        // ---------- Spørgsmål (med det rigtige svar) ----------
        Task<IReadOnlyList<QuestionAdminResponse>> GetQuestionsAsync(Guid quizId);
        Task<Guid> CreateQuestionAsync(Guid quizId, QuestionCreateRequest request);
        Task UpdateQuestionAsync(Guid questionId, QuestionUpdateRequest request);
        Task DeleteQuestionAsync(Guid questionId);

        // ---------- Highscore ----------
        Task ResetHighscoreAsync(Guid quizId);
    }
}
