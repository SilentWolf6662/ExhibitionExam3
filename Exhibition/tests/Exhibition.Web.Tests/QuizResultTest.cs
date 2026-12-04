using Exhibition.ContractsLib.Responses;
using Exhibition.Web.Pages.QuizComponents;

namespace Exhibition.Web.Tests;

// Tester resultatet for ét spørgsmål efter quizzen (bUnit renderer komponenten uden browser)
public class QuizResultTest : BunitContext
{
    private static readonly Guid QuestionId = Guid.NewGuid();
    private static readonly AnswerOptionResponse Pap = new(Guid.NewGuid(), QuestionId, "Pap");
    private static readonly AnswerOptionResponse Rest = new(Guid.NewGuid(), QuestionId, "Rest");
    private static readonly QuestionResponse Question = new(QuestionId, "Hvor skal pap hen?", [Pap, Rest]);

    private IRenderedComponent<QuizResult> RenderResult(Guid chosen, bool isCorrect, string? explanation = null) =>
        Render<QuizResult>(p => p
            .Add(c => c.Question, Question)
            .Add(c => c.ChosenAnswerId, chosen)
            .Add(c => c.IsCorrect, isCorrect)
            .Add(c => c.Explanation, explanation)
            .Add(c => c.Number, 1)
            .Add(c => c.Total, 3));

    // Spørgsmålet, nummeret og alle svarmuligheder vises med bogstaver
    [Fact]
    public void Shows_Question_And_All_Options()
    {
        var cut = RenderResult(Pap.Id, true);

        Assert.Contains("Spørgsmål 1 af 3", cut.Find(".result-header").TextContent);
        Assert.Equal("Hvor skal pap hen?", cut.Find("h3").TextContent);
        var options = cut.FindAll(".option");
        Assert.Equal(2, options.Count);
        Assert.Equal("A", options[0].QuerySelector(".letter")!.TextContent);
        Assert.Equal("Rest", options[1].QuerySelector(".text")!.TextContent);
    }

    // Rigtigt svar: kun det valgte svar farves grønt med ✓
    [Fact]
    public void Correct_Answer_Is_Marked_Correct()
    {
        var cut = RenderResult(Pap.Id, true);

        var chosen = cut.Find(".option.correct");
        Assert.Contains("Pap", chosen.TextContent);
        Assert.Contains("✓", chosen.TextContent);
        Assert.Empty(cut.FindAll(".option.wrong"));
        Assert.Contains("Dit svar er rigtigt.", cut.Find(".feedback.correct").TextContent);
    }

    // Forkert svar: det valgte svar farves rødt med ✗, og det rigtige svar afsløres ikke
    [Fact]
    public void Wrong_Answer_Is_Marked_Wrong_Without_Showing_Correct_Answer()
    {
        var cut = RenderResult(Rest.Id, false);

        var chosen = cut.Find(".option.wrong");
        Assert.Contains("Rest", chosen.TextContent);
        Assert.Contains("✗", chosen.TextContent);
        Assert.Empty(cut.FindAll(".option.correct"));
        Assert.Contains("Dit svar er forkert.", cut.Find(".feedback.wrong").TextContent);
    }

    // Forklaringen står under rigtigt/forkert, så gæsten kan læse den igen på resultatsiden
    [Fact]
    public void Shows_Explanation()
    {
        var cut = RenderResult(Rest.Id, false, "Det kan genanvendes, hvis det er rent og tørt.");

        Assert.Equal("Det kan genanvendes, hvis det er rent og tørt.", cut.Find(".explanation").TextContent);
    }

    // Ældre spørgsmål uden forklaring viser ikke en tom linje
    [Fact]
    public void No_Explanation_Shows_Nothing()
    {
        var cut = RenderResult(Pap.Id, true);

        Assert.Empty(cut.FindAll(".explanation"));
    }
}
