using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.Tests;

// Tester startsidens fire knapper, som både gæstesiden og admin-oversigten bygger med StartPage
public class StartPageTest
{
    private static readonly Guid ExhibitionId = Guid.NewGuid();

    private static QuizResponse Quiz(string title) => new(Guid.NewGuid(), title, [ExhibitionId]);

    private static FactPageResponse FactPage(string title, int slot, string text, Guid? exhibitionId = null)
    {
        var id = exhibitionId ?? ExhibitionId;
        return new FactPageResponse(Guid.NewGuid(), title, [id], [new FactPageButtonResponse(id, slot, text)]);
    }

    // Altid fire knapper i samme rækkefølge
    [Fact]
    public void Always_Four_Buttons_In_Order()
    {
        var buttons = StartPage.Build([Quiz("Affaldsquiz")], [], ExhibitionId);

        Assert.Equal(4, buttons.Count);
        Assert.Equal("Quiz", buttons[0].Text);
        Assert.Equal("/quiz/affaldsquiz", buttons[0].Url);
        Assert.Equal("Affaldshierarki", buttons[1].Text);
        Assert.Equal(StartPage.DefaultFactButton1.Text, buttons[2].Text);
        Assert.Equal(StartPage.DefaultFactButton2.Url, buttons[3].Url);
        Assert.All(buttons, b => Assert.True(b.IsShown));
    }

    // Uden quiz vises quiz-knappen ikke for gæster, men admin får forklaringen
    [Fact]
    public void Quiz_Button_Is_Hidden_Without_Quiz()
    {
        var quiz = StartPage.Build([], [], ExhibitionId)[0];

        Assert.False(quiz.IsShown);
        Assert.Contains("Ingen quiz", quiz.Source);
    }

    // Har udstillingen flere quizzer, vises den første, og admin får besked
    [Fact]
    public void Only_First_Quiz_Is_Shown()
    {
        var quiz = StartPage.Build([Quiz("Første"), Quiz("Anden")], [], ExhibitionId)[0];

        Assert.Equal("/quiz/foerste", quiz.Url);
        Assert.Contains("2 quizzer", quiz.Source);
    }

    // En faktaside med fakta-knap 2 erstatter standard-knappen med sin egen tekst
    [Fact]
    public void Fact_Page_Replaces_Default_Button()
    {
        var buttons = StartPage.Build([], [FactPage("Mød Otto", 2, "Hej Otto")], ExhibitionId);

        Assert.Equal(StartPageButtonKind.DefaultPage, buttons[2].Kind);
        Assert.Equal(StartPageButtonKind.FactPage, buttons[3].Kind);
        Assert.Equal("Hej Otto", buttons[3].Text);
        Assert.Equal("/fakta/moed-otto", buttons[3].Url);
    }

    // En knap valgt på en anden udstilling tæller ikke her
    [Fact]
    public void Button_On_Other_Exhibition_Is_Ignored()
    {
        var buttons = StartPage.Build([], [FactPage("Mød Otto", 1, "Hej Otto", Guid.NewGuid())], ExhibitionId);

        Assert.Equal(StartPageButtonKind.DefaultPage, buttons[2].Kind);
    }
}
