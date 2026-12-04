using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;

namespace Exhibition.Web.Services
{
    public class AdminQuizService(AdminApi api) : IAdminQuizService
    {
        // ---------- Quiz ----------

        public Task<IReadOnlyList<QuizResponse>> GetAllQuizzesAsync() =>
            api.GetAsync<IReadOnlyList<QuizResponse>>("api/quiz");

        public Task<Guid> CreateQuizAsync(QuizCreateRequest request) =>
            api.SendAsync<Guid>(HttpMethod.Post, "api/quiz", request);

        public Task UpdateQuizAsync(Guid quizId, string title) =>
            api.SendAsync(HttpMethod.Put, $"api/quiz/{quizId}", new QuizUpdateRequest(title));

        public Task DeleteQuizAsync(Guid quizId) =>
            api.SendAsync(HttpMethod.Delete, $"api/quiz/{quizId}");

        public Task LinkToExhibitionAsync(Guid quizId, Guid exhibitionId) =>
            api.SendAsync(HttpMethod.Post, $"api/quiz/{quizId}/exhibition/{exhibitionId}");

        public Task UnlinkFromExhibitionAsync(Guid quizId, Guid exhibitionId) =>
            api.SendAsync(HttpMethod.Delete, $"api/quiz/{quizId}/exhibition/{exhibitionId}");

        public Task SetPublishedAsync(Guid quizId, bool isPublished) =>
            api.SendAsync(HttpMethod.Put, $"api/quiz/{quizId}/published", new PublishRequest(isPublished));

        public Task<DraftStatusResponse> GetDraftStatusAsync(Guid quizId) =>
            api.GetAsync<DraftStatusResponse>($"api/quiz/{quizId}/draft-status");

        public Task DiscardChangesAsync(Guid quizId) =>
            api.SendAsync(HttpMethod.Post, $"api/quiz/{quizId}/discard");

        // ---------- Spørgsmål ----------

        public Task<IReadOnlyList<QuestionAdminResponse>> GetQuestionsAsync(Guid quizId) =>
            api.GetAsync<IReadOnlyList<QuestionAdminResponse>>($"api/quiz/{quizId}/question/admin");

        public Task<Guid> CreateQuestionAsync(Guid quizId, QuestionCreateRequest request) =>
            api.SendAsync<Guid>(HttpMethod.Post, $"api/quiz/{quizId}/question", request);

        public Task UpdateQuestionAsync(Guid questionId, QuestionUpdateRequest request) =>
            api.SendAsync(HttpMethod.Put, $"api/question/{questionId}", request);

        public Task DeleteQuestionAsync(Guid questionId) =>
            api.SendAsync(HttpMethod.Delete, $"api/question/{questionId}");

        // ---------- Highscore ----------

        public Task ResetHighscoreAsync(Guid quizId) =>
            api.SendAsync(HttpMethod.Delete, $"api/highscore/quiz/{quizId}");
    }
}
