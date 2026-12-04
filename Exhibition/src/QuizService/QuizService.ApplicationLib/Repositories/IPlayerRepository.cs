using QuizService.DomainLib.Entities;

namespace QuizService.ApplicationLib.Repositories;
public interface IPlayerRepository
{
    Task AddAsync(Player player);

    // Returnerer null hvis spilleren ikke findes
    Task<Player?> GetByIdAsync(Guid id);

    Task UpdateAsync(Player player);

    Task DeleteAsync(Player player);
}

