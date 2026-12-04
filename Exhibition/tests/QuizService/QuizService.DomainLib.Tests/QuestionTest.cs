using Exhibition.SharedKernelLib.Exceptions;
using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// Tester reglerne for Question
public class QuestionTest
{
    // Gyldigt spørgsmål med svarmuligheder og rigtigt svar
    [Fact]
    public void Create_Question()
    {
        var question = CreateQuestion("  Hvor skal pap hen?  ", ["Pap", "Rest", "Plast"], 0);

        Assert.NotEqual(Guid.Empty, question.Id);
        Assert.NotEqual(Guid.Empty, question.QuizId);
        Assert.Equal("Hvor skal pap hen?", question.Context);
        Assert.Equal(3, question.AnswerOptions.Count);
        Assert.Equal(question.AnswerOptions[0].Id, question.CorrectAnswerId);
    }

    // Tekst er påkrævet
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Question_Without_Text_Throws(string? context)
    {
        Assert.Throws<DomainException>(() => CreateQuestion(context!, ["Pap", "Rest"], 0));
    }

    // Mindst 2 svarmuligheder
    [Fact]
    public void Create_Question_With_Less_Than_Two_Answers_Throws()
    {
        Assert.Throws<DomainException>(() => CreateQuestion("Hvor skal pap hen?", ["Pap"], 0));
    }

    // Det rigtige svar skal være en af svarmulighederne
    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void Create_Question_With_Correct_Answer_Outside_Options_Throws(int correctAnswerIndex)
    {
        Assert.Throws<DomainException>(() => CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], correctAnswerIndex));
    }

    // Svarmulighederne vises i den rækkefølge de blev givet
    [Fact]
    public void AnswerOptions_Keep_Their_Order()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest", "Plast"], 0);

        Assert.Equal(["Pap", "Rest", "Plast"], question.AnswerOptions.Select(o => o.Context));
        Assert.Equal([0, 1, 2], question.AnswerOptions.Select(o => o.SortOrder));
    }

    // Kun det rigtige svar giver true
    [Fact]
    public void IsCorrect()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0);

        Assert.True(question.IsCorrect(question.AnswerOptions[0].Id));
        Assert.False(question.IsCorrect(question.AnswerOptions[1].Id));
        Assert.False(question.IsCorrect(Guid.NewGuid()));
    }

    // Kender kun sine egne svarmuligheder
    [Fact]
    public void HasAnswerOption()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0);

        Assert.True(question.HasAnswerOption(question.AnswerOptions[1].Id));
        Assert.False(question.HasAnswerOption(Guid.NewGuid()));
    }

    // ---------- Forklaring ----------

    // Gæsten skal altid have en kort forklaring efter sit svar
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Question_Without_Explanation_Throws(string? explanation)
    {
        Assert.Throws<DomainException>(() => CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0, explanation!));
    }

    // Forklaringen må ikke afsløre det rigtige svar, ellers kan gæsten bare tage quizzen igen
    [Theory]
    [InlineData("Det skal i pap.")]
    [InlineData("PAP er rigtigt")]
    public void Explanation_That_Reveals_Correct_Answer_Throws(string explanation)
    {
        Assert.Throws<DomainException>(() => CreateQuestion("Hvor skal en papkasse hen?", ["Pap", "Rest"], 0, explanation));
    }

    // Kun hele ord tæller, så svaret "Ja" ikke rammer ordet "jagt"
    [Fact]
    public void Answer_Inside_Another_Word_Is_Not_A_Reveal()
    {
        var question = CreateQuestion("Må man fiske her?", ["Ja", "Nej"], 0, "Der er regler for jagt og fiskeri.");

        Assert.Equal("Der er regler for jagt og fiskeri.", question.Explanation);
    }

    // Et forkert svar må gerne nævnes
    [Fact]
    public void Explanation_May_Mention_Wrong_Answer()
    {
        var question = CreateQuestion("Hvor skal en papkasse hen?", ["Pap", "Rest"], 0, "Den skal ikke i rest.");

        Assert.Equal("Den skal ikke i rest.", question.Explanation);
    }

    [Fact]
    public void Explanation_Is_Trimmed()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0, "  Det kan genanvendes.  ");

        Assert.Equal("Det kan genanvendes.", question.Explanation);
    }

    // Forklaringen skal kunne læses hurtigt på touchskærmen
    [Fact]
    public void Explanation_Longer_Than_Max_Throws()
    {
        var tooLong = new string('a', Question.MaxExplanationLength + 1);

        Assert.Throws<DomainException>(() => CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0, tooLong));
    }

    [Fact]
    public void Explanation_Of_Max_Length_Is_Allowed()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0, new string('a', Question.MaxExplanationLength));

        Assert.Equal(Question.MaxExplanationLength, question.Explanation.Length);
    }

    // Admin kan rette spørgsmål og svar online
    [Fact]
    public void Update_Question()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var oldId = question.Id;

        question.Update("Hvor skal glas hen?", ["Glas", "Metal", "Rest"], 2, "Glas kan smeltes om.");

        Assert.Equal(oldId, question.Id);
        Assert.Equal("Hvor skal glas hen?", question.Context);
        Assert.Equal(3, question.AnswerOptions.Count);
        Assert.Equal(question.AnswerOptions[2].Id, question.CorrectAnswerId);
    }

    // En fejlet rettelse efterlader ikke et halvt spørgsmål
    [Fact]
    public void Update_Question_With_Invalid_Data_Throws_And_Keeps_Old()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var oldCorrectId = question.CorrectAnswerId;

        Assert.Throws<DomainException>(() => question.Update("Hvor skal glas hen?", ["Glas"], 0, Explanation));

        Assert.Equal("Hvor skal pap hen?", question.Context);
        Assert.Equal(2, question.AnswerOptions.Count);
        Assert.Equal(oldCorrectId, question.CorrectAnswerId);
    }

    // Listen er read-only, så svar kun ændres gennem spørgsmålet
    [Fact]
    public void AnswerOptions_Cannot_Be_Changed_From_Outside()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0);

        Assert.IsType<ReadOnlyCollection<AnswerOption>>(question.AnswerOptions);
    }
}
