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

    // Admin kan rette spørgsmål og svar online
    [Fact]
    public void Update_Question()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var oldId = question.Id;

        question.Update("Hvor skal glas hen?", ["Glas", "Metal", "Rest"], 2);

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

        Assert.Throws<DomainException>(() => question.Update("Hvor skal glas hen?", ["Glas"], 0));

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
