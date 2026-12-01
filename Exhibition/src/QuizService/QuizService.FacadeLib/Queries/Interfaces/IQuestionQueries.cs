using QuizService.FacadeLib.Queries.DTOs;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IQuestionQueries
    {
        Task<IReadOnlyList<QuestionDto>> GetAllAsync();

        Task<QuestionDto?> GetQuestionByIdAsync(Guid id);
    }
}
