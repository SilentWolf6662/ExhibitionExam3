using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IQuestionService
    {
        Task<IReadOnlyList<QuestionResponse>> GetQuestionsForQuizAsync(Guid quizId);
    }
}
