using System;
using System.Collections.Generic;
using System.Text;
using QuizService.DomainLib.Entities;

namespace QuizService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer Quizzer. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IQuizRepository
{
    Task AddAsync(Quiz exhibition);

    // Returnerer null hvis Quizzen ikke findes
    Task<Quiz?> GetByIdAsync(Guid id);

    Task UpdateAsync(Quiz exhibition);

    Task DeleteAsync(Quiz exhibition);
}
