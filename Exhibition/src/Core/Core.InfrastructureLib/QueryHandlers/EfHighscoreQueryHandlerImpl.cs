using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Core.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.InfrastructureLib.QueryHandlers;

using Core.DomainLib.Entities;

/// <summary>
/// EF Core-implementering af IHighscoreQueries (MySQL).
/// </summary>
public class EfHighscoreQueryHandlerImpl(CoreDbContext db) : IHighscoreQueries
{
    public async Task<IReadOnlyList<HighscoreDto>> GetTopForQuizAsync(Guid quizId, int count)
    {
        // Sorteringen sker i databasen, så kun de bedste hentes.
        // Ved samme procent står den, der fik den først, øverst
        var highscores = await db.Highscores
            .AsNoTracking()
            .Where(h => h.QuizId == quizId)
            .OrderByDescending(h => (double)h.CorrectAnswers / h.TotalQuestions)
            .ThenBy(h => h.AchievedAt)
            .Take(count)
            .ToListAsync();

        // PlayerNumber og ScorePercentage beregnes i domænet, så de laves først her og ikke i SQL
        return highscores.Select(ToDto).ToList();
    }

    public async Task<HighscoreDto?> GetByIdAsync(Guid id)
    {
        var highscore = await db.Highscores.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
        return highscore is null ? null : ToDto(highscore);
    }

    public async Task<HighscoreComparisonDto?> GetComparisonAsync(Guid playerId)
    {
        var own = await db.Highscores.AsNoTracking().FirstOrDefaultAsync(h => h.Id == playerId);
        if (own is null)
            return null;

        // Procenten beregnes i domænet, så alle resultater for quizzen hentes (kun få kolonner pr. række)
        var all = await db.Highscores
            .AsNoTracking()
            .Where(h => h.QuizId == own.QuizId)
            .ToListAsync();

        var comparison = HighscoreComparison.Calculate(own.ScorePercentage, all.Select(h => h.ScorePercentage).ToList());
        return new HighscoreComparisonDto(comparison.TotalPlayers, comparison.BetterThanPercentage, comparison.AveragePercentage);
    }

    private static HighscoreDto ToDto(Highscore h) =>
        new(h.PlayerNumber.ToString(), h.ScorePercentage, h.CorrectAnswers, h.TotalQuestions, h.AchievedAt);
}
