using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

/// <summary>
/// Gæstens resultat sammenlignet med alle gæster, der har taget samme quiz.
/// TotalPlayers tæller gæsten selv med. BetterThanPercentage er hvor mange procent af de andre gæster,
/// der fik et lavere resultat. AveragePercentage er gennemsnittet for alle gæster
/// </summary>
public record HighscoreComparison(int TotalPlayers, int BetterThanPercentage, int AveragePercentage)
{
    // Ingen andre har taget quizzen endnu, så der er intet at sammenligne med
    public bool IsOnlyPlayer => TotalPlayers == 1;

    /// <param name="ownPercentage">Gæstens eget resultat i procent</param>
    /// <param name="allPercentages">Alle gæsters resultater i procent, inklusive gæstens eget</param>
    public static HighscoreComparison Calculate(int ownPercentage, IReadOnlyCollection<int> allPercentages)
    {
        if (allPercentages.Count == 0)
            throw new DomainException("Der skal være mindst ét resultat at sammenligne med");

        var others = allPercentages.Count - 1;

        // Kun dem, der fik færre procent, tæller. Samme resultat er ikke "bedre end"
        var lower = allPercentages.Count(p => p < ownPercentage);
        var betterThan = others == 0 ? 0 : Round(100.0 * lower / others);

        return new HighscoreComparison(allPercentages.Count, betterThan, Round(allPercentages.Average()));
    }

    // Samme afrunding som Highscore.ScorePercentage
    private static int Round(double value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);
}
