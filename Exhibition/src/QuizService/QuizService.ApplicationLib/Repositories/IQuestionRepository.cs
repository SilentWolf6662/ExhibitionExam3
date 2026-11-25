using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer spørgsmål. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IQuestionRepository
{
    Task AddAsync(Question question);

    // Returnerer null hvis spørgsmålet ikke findes
    Task<Question?> GetByIdAsync(Guid id);

    // Finder spørgsmålet som svarmuligheden hører til. Null hvis svarmuligheden ikke findes
    Task<Question?> GetByAnswerOptionIdAsync(Guid answerOptionId);

    Task UpdateAsync(Question question);

    Task DeleteAsync(Question question);
}
