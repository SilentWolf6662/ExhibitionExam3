using Exhibition.SharedKernelLib.Exceptions;
using QuizService.DomainLib.Entities;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// AnswerOption har en internal constructor, så den oprettes gennem Question
public class AnswerOptionTest
{
    // Svarmulighed får Id, og teksten trimmes
    [Fact]
    public void Create_AnswerOption()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["  Pap  ", "Rest"], 0);

        var option = question.AnswerOptions[0];

        Assert.NotEqual(Guid.Empty, option.Id);
        Assert.Equal(question.Id, option.QuestionId);
        Assert.Equal("Pap", option.Context);
    }

    // Hver svarmulighed får sit eget Id
    [Fact]
    public void AnswerOptions_Get_Different_Ids()
    {
        var question = CreateQuestion("Hvor skal pap hen?", ["Pap", "Rest", "Plast"], 0);

        var ids = question.AnswerOptions.Select(o => o.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    // Tekst er påkrævet
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_AnswerOption_Without_Text_Throws(string text)
    {
        Assert.Throws<DomainException>(() => CreateQuestion("Hvor skal pap hen?", ["Pap", text], 0));
    }
}
