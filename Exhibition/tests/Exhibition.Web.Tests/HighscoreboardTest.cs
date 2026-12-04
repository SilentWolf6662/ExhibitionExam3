using Exhibition.ContractsLib.Responses;
using Exhibition.Web.Pages.QuizComponents;
using Exhibition.Web.ServiceInterfaces;

namespace Exhibition.Web.Tests;

// Tester highscore-listen. API'et erstattes af en falsk service, så testen ikke kræver en server
public class HighscoreboardTest : BunitContext
{
    private readonly FakeHighscoreService service = new();

    public HighscoreboardTest()
    {
        Services.AddSingleton<IHighscoreService>(service);
    }

    private static HighscoreResponse Score(string playerNumber, int percent) =>
        new(playerNumber, percent, percent / 25, 4, DateTime.UtcNow);

    private IRenderedComponent<Highscoreboard> RenderBoard(HighscoreResponse? ownScore = null) =>
        Render<Highscoreboard>(p => p
            .Add(c => c.QuizId, Guid.NewGuid())
            .Add(c => c.OwnScore, ownScore));

    // Ingen resultater endnu: en venlig besked i stedet for en tom liste
    [Fact]
    public void Shows_Message_When_No_One_Has_Finished()
    {
        var cut = RenderBoard();

        Assert.Contains("Ingen har gennemført quizzen endnu", cut.Find(".empty").TextContent);
        Assert.Empty(cut.FindAll(".hs-row"));
    }

    // Listen viser alle resultater i rækkefølge med procent
    [Fact]
    public void Shows_Scores_In_Order_With_Percent()
    {
        service.Scores = [Score("1001", 100), Score("1002", 75), Score("1003", 50)];

        var cut = RenderBoard();

        var rows = cut.FindAll(".list .hs-row");
        Assert.Equal(3, rows.Count);
        Assert.Contains("1001", rows[0].TextContent);
        Assert.Contains("100 %", rows[0].TextContent);
        Assert.Contains("50 %", rows[2].TextContent);
    }

    // Podiet viser 2., 1. og 3. plads, med kronen på vinderen i midten
    [Fact]
    public void Podium_Shows_Top_Three_With_Winner_In_The_Middle()
    {
        service.Scores = [Score("1001", 100), Score("1002", 75), Score("1003", 50), Score("1004", 25)];

        var cut = RenderBoard();

        var places = cut.FindAll(".podium-place");
        Assert.Equal(3, places.Count);
        Assert.Contains("1002", places[0].TextContent);
        Assert.Contains("1001", places[1].TextContent);
        Assert.Contains("👑", places[1].TextContent);
        Assert.Contains("1003", places[2].TextContent);
    }

    // Gæstens egen linje fremhæves, når den er i top 10
    [Fact]
    public void Highlights_Own_Score_In_The_List()
    {
        var own = Score("1002", 75);
        service.Scores = [Score("1001", 100), own];

        var cut = RenderBoard(own);

        var me = cut.Find(".hs-row.me");
        Assert.Contains("1002", me.TextContent);
        Assert.Empty(cut.FindAll(".own-separator"));
    }

    // Uden for top 10 vises gæstens egen score under listen
    [Fact]
    public void Shows_Own_Score_Below_List_When_Not_In_Top()
    {
        service.Scores = [Score("1001", 100), Score("1002", 75)];

        var cut = RenderBoard(Score("1099", 25));

        Assert.NotNull(cut.Find(".own-separator"));
        var me = cut.Find(".hs-row.me");
        Assert.Contains("Dig", me.TextContent);
        Assert.Contains("1099", me.TextContent);
        Assert.Contains("25 %", me.TextContent);
    }

    // Falsk IHighscoreService, der returnerer de resultater testen sætter
    private class FakeHighscoreService : IHighscoreService
    {
        public IReadOnlyList<HighscoreResponse> Scores { get; set; } = [];

        public Task<IReadOnlyList<HighscoreResponse>> GetTopForQuizAsync(Guid quizId, int count = 10) =>
            Task.FromResult(Scores);

        public Task<HighscoreResponse?> GetForPlayerAsync(Guid playerId) =>
            Task.FromResult(Scores.FirstOrDefault());

        // Bruges ikke af Highscoreboard
        public Task<HighscoreComparisonResponse?> GetComparisonAsync(Guid playerId) =>
            Task.FromResult<HighscoreComparisonResponse?>(null);
    }
}
