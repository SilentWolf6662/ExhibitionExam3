using FactService.DomainLib.Entities;

namespace FactService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer MediaBoxes. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IMediaBoxRepository
{
    Task CreateAsync(MediaBox mediaBox);

    // Returnerer null hvis mediaBox ikke findes
    Task<MediaBox?> GetByIdAsync(Guid Id);

    Task UpdateAsync(MediaBox mediaBox);

    Task DeleteAsync(MediaBox mediaBox);
}
