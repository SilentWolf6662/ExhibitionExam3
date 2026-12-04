using Exhibition.ContractsLib.Responses;
using Exhibition.Web.Pages.QuizComponents;

namespace Exhibition.Web.Tests;

// Tester boksen på highscore-siden, der sammenligner gæsten med alle gæster
public class HighscoreComparisonBoxTest : BunitContext
{
    private IRenderedComponent<HighscoreComparisonBox> RenderBox(HighscoreComparisonResponse comparison, int own) =>
        Render<HighscoreComparisonBox>(p => p
            .Add(c => c.Comparison, comparison)
            .Add(c => c.OwnPercentage, own));

    [Fact]
    public void Shows_Better_Than_Total_And_Average()
    {
        var cut = RenderBox(new HighscoreComparisonResponse(143, 72, 61), own: 80);

        Assert.Contains("bedre end 72 % af gæsterne", cut.Find(".headline").TextContent);
        var details = cut.Find(".details").TextContent;
        Assert.Contains("143 gæster", details);
        Assert.Contains("Gennemsnittet er 61 %", details);
        Assert.Contains("du fik 80 %", details);
    }

    // Den første gæst får en anden tekst end "bedre end 0 %"
    [Fact]
    public void First_Guest_Gets_Own_Message()
    {
        var cut = RenderBox(new HighscoreComparisonResponse(1, 0, 80), own: 80);

        Assert.Contains("den første", cut.Find(".headline").TextContent);
        Assert.Empty(cut.FindAll(".details"));
    }
}
