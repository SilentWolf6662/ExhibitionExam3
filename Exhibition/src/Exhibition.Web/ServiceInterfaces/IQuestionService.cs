namespace Exhibition.Web.ServiceInterfaces
{
    public interface IQuestionService
    {
        Task<IReadOnlyList<dynamic>> GetQuestionsForQuizByQuizIdAsync(Guid quizId);
    }
}
