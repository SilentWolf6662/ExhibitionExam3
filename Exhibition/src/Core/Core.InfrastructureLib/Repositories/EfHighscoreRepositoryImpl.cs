using Core.ApplicationLib.Repositories;
using Core.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.InfrastructureLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// EF Core-implementering af IHighscoreRepository (MySQL)
/// </summary>
public class EfHighscoreRepositoryImpl(CoreDbContext db) : IHighscoreRepository
{
    public async Task AddAsync(Highscore highscore)
    {
        db.Highscores.Add(highscore);
        await db.SaveChangesAsync();
    }

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Highscore?> GetByIdAsync(Guid id) =>
        await db.Highscores.FindAsync(id);

    public async Task UpdateAsync(Highscore highscore) =>
        await db.SaveChangesAsync();

    public async Task DeleteByQuizIdAsync(Guid quizId)
    {
        var highscores = await db.Highscores.Where(h => h.QuizId == quizId).ToListAsync();

        db.Highscores.RemoveRange(highscores);
        await db.SaveChangesAsync();
    }
}