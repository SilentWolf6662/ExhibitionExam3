using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer Quizzer. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IQuestionRepository
{
    Task AddAsync(Question question);

    // Returnerer null hvis question ikke findes
    Task<Question?> GetByIdAsync(Guid id);

    Task UpdateAsync(Question question);

    Task DeleteAsync(Question question);
}
