using QuizService.FacadeLib.Queries.DTOs;

namespace QuizService.FacadeLib.Queries.Interfaces

{
    public interface IQuizQueries
    {
        Task<IReadOnlyList<QuizDto>> GetAllAsync();

        Task<QuizDto?> GetQuizByIdAsync(Guid id);

        Task<IReadOnlyList<QuizDto>> GetQuizzesByExhibitionIdAsync(Guid id);
    }
}