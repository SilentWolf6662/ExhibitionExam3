using Exhibition.Web.Pages.QuizComponents;

namespace Exhibition.Web.Tests;

// Tester feedbacken, som gæsten ser lige efter hvert svar
public class AnswerFeedbackPanelTest : BunitContext
{
    private IRenderedComponent<AnswerFeedbackPanel> RenderPanel(bool isCorrect, bool isLast = false, Action? onNext = null) =>
        Render<AnswerFeedbackPanel>(p => p
            .Add(c => c.IsCorrect, isCorrect)
            .Add(c => c.Explanation, "Batterier er farligt affald.")
            .Add(c => c.IsLastQuestion, isLast)
            .Add(c => c.OnNext, onNext ?? (() => { })));

    [Fact]
    public void Correct_Answer_Shows_Rigtigt_And_Explanation()
    {
        var cut = RenderPanel(isCorrect: true);

        Assert.Contains("Rigtigt", cut.Find(".verdict").TextContent);
        Assert.Equal("Batterier er farligt affald.", cut.Find(".explanation").TextContent);
        Assert.NotNull(cut.Find(".answer-feedback.correct"));
    }

    // Også et forkert svar får forklaringen, så gæsten lærer det rigtige
    [Fact]
    public void Wrong_Answer_Shows_Explanation_Too()
    {
        var cut = RenderPanel(isCorrect: false);

        Assert.Contains("Ikke helt", cut.Find(".verdict").TextContent);
        Assert.Equal("Batterier er farligt affald.", cut.Find(".explanation").TextContent);
    }

    [Theory]
    [InlineData(false, "Næste spørgsmål")]
    [InlineData(true, "Se dit resultat")]
    public void Button_Text_Depends_On_Last_Question(bool isLast, string expected)
    {
        var cut = RenderPanel(isCorrect: true, isLast: isLast);

        Assert.Contains(expected, cut.Find("button").TextContent);
    }

    // Gæsten bestemmer selv, hvornår der fortsættes
    [Fact]
    public void Button_Calls_OnNext()
    {
        var clicked = false;
        var cut = RenderPanel(isCorrect: true, onNext: () => clicked = true);

        cut.Find("button").Click();

        Assert.True(clicked);
    }
}
