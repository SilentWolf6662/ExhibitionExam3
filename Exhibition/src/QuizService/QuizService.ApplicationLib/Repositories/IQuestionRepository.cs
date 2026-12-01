using QuizService.DomainLib.Entities;

namespace QuizService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer Questions. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IQuestionRepository
{
    Task CreateAsync(Question question);

    // Returnerer null hvis question ikke findes
    Task<Question?> GetByIdAsync(Guid id);

    // Finder spørgsmålet som svarmuligheden hører til. Null hvis svarmuligheden ikke findes
    Task<Question?> GetByAnswerOptionIdAsync(Guid answerOptionId);

    Task UpdateAsync(Question question);

    Task DeleteAsync(Question question);
}
