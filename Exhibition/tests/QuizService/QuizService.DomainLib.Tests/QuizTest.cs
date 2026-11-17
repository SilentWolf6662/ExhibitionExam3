using Exhibition.SharedKernelLib.Exceptions;
using QuizService.DomainLib.Entities;

namespace QuizService.DomainLib.Tests;

// Tester reglerne for Quiz
public class QuizTest
{
    // Ny quiz starter uden spørgsmål og udstillinger
    [Fact]
    public void Create_Quiz()
    {
        var quiz = new Quiz("  Sortering  ");

        Assert.NotEqual(Guid.Empty, quiz.Id);
        Assert.Equal("Sortering", quiz.Title);
        Assert.Empty(quiz.QuestionIds);
        Assert.Empty(quiz.ExhibitionIds);
    }

    // Titel er påkrævet
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Quiz_Without_Title_Throws(string? title)
    {
        Assert.Throws<DomainException>(() => new Quiz(title!));
    }

    // Admin kan omdøbe quizzen
    [Fact]
    public void Rename_Quiz()
    {
        var quiz = new Quiz("Sortering");

        quiz.Rename("Genbrug");

        Assert.Equal("Genbrug", quiz.Title);
    }

    // En fejlet omdøbning beholder den gamle titel
    [Fact]
    public void Rename_Quiz_Without_Title_Throws_And_Keeps_Old()
    {
        var quiz = new Quiz("Sortering");

        Assert.Throws<DomainException>(() => quiz.Rename(""));
        Assert.Equal("Sortering", quiz.Title);
    }

    // Spørgsmål kan tilføjes
    [Fact]
    public void Add_Question()
    {
        var quiz = new Quiz("Sortering");
        var questionId = Guid.NewGuid();

        quiz.AddQuestion(questionId);

        Assert.Single(quiz.QuestionIds);
        Assert.True(quiz.ContainsQuestion(questionId));
    }

    // Spørgsmålene stilles i den rækkefølge de blev tilføjet
    [Fact]
    public void Questions_Keep_Their_Order()
    {
        var quiz = new Quiz("Sortering");
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        quiz.AddQuestion(first);
        quiz.AddQuestion(second);

        Assert.Equal([first, second], quiz.QuestionIds);
    }

    // Nyt spørgsmål kommer sidst, også efter et er fjernet
    [Fact]
    public void New_Question_Comes_Last_After_Remove()
    {
        var quiz = new Quiz("Sortering");
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var third = Guid.NewGuid();
        quiz.AddQuestion(first);
        quiz.AddQuestion(second);

        quiz.RemoveQuestion(first);
        quiz.AddQuestion(third);

        Assert.Equal([second, third], quiz.QuestionIds);
    }

    // Samme spørgsmål kan ikke være i quizzen to gange
    [Fact]
    public void Add_Same_Question_Twice_Throws()
    {
        var quiz = new Quiz("Sortering");
        var questionId = Guid.NewGuid();
        quiz.AddQuestion(questionId);

        Assert.Throws<DomainException>(() => quiz.AddQuestion(questionId));
        Assert.Single(quiz.QuestionIds);
    }

    // Et tomt Id er ikke tilladt
    [Fact]
    public void Add_Empty_Question_Id_Throws()
    {
        var quiz = new Quiz("Sortering");

        Assert.Throws<DomainException>(() => quiz.AddQuestion(Guid.Empty));
    }

    // Gruppens valg: et spørgsmål kan genbruges i flere quizzer
    [Fact]
    public void Same_Question_Can_Be_In_Two_Quizzes()
    {
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var sortering = new Quiz("Sortering");
        var genbrug = new Quiz("Genbrug");

        sortering.AddQuestion(question.Id);
        genbrug.AddQuestion(question.Id);

        Assert.True(sortering.ContainsQuestion(question.Id));
        Assert.True(genbrug.ContainsQuestion(question.Id));
    }

    // Spørgsmål kan fjernes fra quizzen
    [Fact]
    public void Remove_Question()
    {
        var quiz = new Quiz("Sortering");
        var questionId = Guid.NewGuid();
        quiz.AddQuestion(questionId);

        quiz.RemoveQuestion(questionId);

        Assert.False(quiz.ContainsQuestion(questionId));
    }

    // Kan ikke fjerne et spørgsmål der ikke er i quizzen
    [Fact]
    public void Remove_Unknown_Question_Throws()
    {
        var quiz = new Quiz("Sortering");

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(Guid.NewGuid()));
    }

    // En quiz kan først spilles når den har spørgsmål
    [Fact]
    public void CanBePlayed_Only_With_Questions()
    {
        var quiz = new Quiz("Sortering");
        Assert.False(quiz.CanBePlayed);

        quiz.AddQuestion(Guid.NewGuid());
        Assert.True(quiz.CanBePlayed);
    }

    // Quizzen kan kobles til en udstilling
    [Fact]
    public void Add_Exhibition()
    {
        var quiz = new Quiz("Sortering");
        var exhibitionId = Guid.NewGuid();

        quiz.AddExhibition(exhibitionId);

        Assert.Equal([exhibitionId], quiz.ExhibitionIds);
    }

    // Samme udstilling kan ikke tilføjes to gange
    [Fact]
    public void Add_Same_Exhibition_Twice_Throws()
    {
        var quiz = new Quiz("Sortering");
        var exhibitionId = Guid.NewGuid();
        quiz.AddExhibition(exhibitionId);

        Assert.Throws<DomainException>(() => quiz.AddExhibition(exhibitionId));
    }

    // Et tomt Id er ikke tilladt
    [Fact]
    public void Add_Empty_Exhibition_Id_Throws()
    {
        var quiz = new Quiz("Sortering");

        Assert.Throws<DomainException>(() => quiz.AddExhibition(Guid.Empty));
    }

    // Udstilling kan fjernes fra quizzen
    [Fact]
    public void Remove_Exhibition()
    {
        var quiz = new Quiz("Sortering");
        var exhibitionId = Guid.NewGuid();
        quiz.AddExhibition(exhibitionId);

        quiz.RemoveExhibition(exhibitionId);

        Assert.Empty(quiz.ExhibitionIds);
    }
}
