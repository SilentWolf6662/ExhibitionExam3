namespace FactService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer FactBoxes. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IFactBoxRepository
{
    //// Returnerer null hvis factBox ikke findes
    //Task<FactBox?> GetByIdAsync(Guid id);

    //// Finder factBox som svarmuligheden hører til. Null hvis svarmuligheden ikke findes
    //Task<FactBox?> GetByAnswerOptionIdAsync(Guid answerOptionId);

    //Task UpdateAsync(FactBox factBox);

    //Task DeleteAsync(FactBox factBox);
}
