using Core.DomainLib.Entities;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Tests;

// Tester sammenligningen med alle gæster, som vises på highscore-siden
public class HighscoreComparisonTest
{
    // Gæsten (75 %) slog 2 af de 3 andre (50 % og 25 %), men ikke den med 100 %
    [Fact]
    public void Counts_Other_Guests_With_Lower_Score()
    {
        var comparison = HighscoreComparison.Calculate(75, [75, 50, 25, 100]);

        Assert.Equal(4, comparison.TotalPlayers);
        Assert.Equal(67, comparison.BetterThanPercentage); // 2 af 3 = 66,7 %
        Assert.Equal(63, comparison.AveragePercentage);    // 250 / 4 = 62,5 → 63
    }

    // Samme resultat er ikke "bedre end"
    [Fact]
    public void Equal_Scores_Do_Not_Count_As_Beaten()
    {
        var comparison = HighscoreComparison.Calculate(50, [50, 50, 50]);

        Assert.Equal(0, comparison.BetterThanPercentage);
        Assert.Equal(50, comparison.AveragePercentage);
    }

    [Fact]
    public void Best_Guest_Beats_Everyone()
    {
        var comparison = HighscoreComparison.Calculate(100, [100, 0, 50]);

        Assert.Equal(100, comparison.BetterThanPercentage);
    }

    [Fact]
    public void Worst_Guest_Beats_Nobody()
    {
        var comparison = HighscoreComparison.Calculate(0, [0, 100, 50]);

        Assert.Equal(0, comparison.BetterThanPercentage);
    }

    // Den første gæst har ingen at sammenligne med
    [Fact]
    public void First_Guest_Is_Only_Player()
    {
        var comparison = HighscoreComparison.Calculate(80, [80]);

        Assert.True(comparison.IsOnlyPlayer);
        Assert.Equal(1, comparison.TotalPlayers);
        Assert.Equal(0, comparison.BetterThanPercentage);
        Assert.Equal(80, comparison.AveragePercentage);
    }

    [Fact]
    public void No_Results_Throws()
    {
        Assert.Throws<DomainException>(() => HighscoreComparison.Calculate(80, []));
    }
}
