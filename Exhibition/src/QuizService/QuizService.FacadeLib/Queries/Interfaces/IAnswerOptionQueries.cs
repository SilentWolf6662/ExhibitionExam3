using QuizService.FacadeLib.Queries.DTOs;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IAnswerOptionQueries
    {
        Task<IReadOnlyList<AnswerOptionDto>> GetAllAsync();

        Task<AnswerOptionDto?> GetAnswerOptionByIdAsync(Guid id);
    }
}
