using Core.DomainLib.Entities;

namespace Core.ApplicationLib.Repositories;

/// <summary>
/// Gemmer highscores. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IHighscoreRepository
{
    Task AddAsync(Highscore highscore);

    // Returnerer null hvis spilleren ikke har en highscore endnu. Id = PlayerId
    Task<Highscore?> GetByIdAsync(Guid id);

    Task UpdateAsync(Highscore highscore);

    // Bruges til nulstilling
    Task DeleteByQuizIdAsync(Guid quizId);
}
