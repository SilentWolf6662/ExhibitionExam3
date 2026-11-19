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
        var quiz = Quiz.Create("  Sortering  ");

        Assert.NotEqual(Guid.Empty, quiz.Id);
        Assert.Equal("Sortering", quiz.Title);
        Assert.Empty(quiz.questions);
        Assert.Empty(quiz.ExhibitionIds);
    }

    // Titel er påkrævet
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Quiz_Without_Title_Throws(string? title)
    {
        Assert.Throws<DomainException>(() => Quiz.Create(title!));
    }

    // Admin kan omdøbe quizzen
    [Fact]
    public void Rename_Quiz()
    {
        var quiz = Quiz.Create("Sortering");

        quiz.Rename("Genbrug");

        Assert.Equal("Genbrug", quiz.Title);
    }

    // En fejlet omdøbning beholder den gamle titel
    [Fact]
    public void Rename_Quiz_Without_Title_Throws_And_Keeps_Old()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Throws<DomainException>(() => quiz.Rename(""));
        Assert.Equal("Sortering", quiz.Title);
    }

    // Spørgsmål kan tilføjes
    [Fact]
    public void Add_Question()
    {
        var quiz = Quiz.Create("Sortering");
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);

        quiz.AddQuestion(question);

        Assert.Same(question, Assert.Single(quiz.questions));
        Assert.True(quiz.ContainsQuestion(question.Id));
    }

    // Spørgsmålene stilles i den rækkefølge de blev tilføjet
    [Fact]
    public void Questions_Keep_Their_Order()
    {
        var quiz = Quiz.Create("Sortering");
        var first = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var second = new Question("Hvor skal glas hen?", ["Glas", "Plast"], 0);

        quiz.AddQuestion(first);
        quiz.AddQuestion(second);

        Assert.Equal([first.Id, second.Id], quiz.questions.Select(question => question.Id));
    }

    // Nyt spørgsmål kommer sidst, også efter et er fjernet
    [Fact]
    public void New_Question_Comes_Last_After_Remove()
    {
        var quiz = Quiz.Create("Sortering");
        var first = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var second = new Question("Hvor skal glas hen?", ["Glas", "Plast"], 0);
        var third = new Question("Hvor skal metal hen?", ["Metal", "Rest"], 0);
        quiz.AddQuestion(first);
        quiz.AddQuestion(second);

        quiz.RemoveQuestion(first.Id);
        quiz.AddQuestion(third);

        Assert.Equal([second.Id, third.Id], quiz.questions.Select(question => question.Id));
    }

    // Samme spørgsmål kan ikke være i quizzen to gange
    [Fact]
    public void Add_Same_Question_Twice_Throws()
    {
        var quiz = Quiz.Create("Sortering");
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        quiz.AddQuestion(question);

        Assert.Throws<DomainException>(() => quiz.AddQuestion(question));
        Assert.Single(quiz.questions);
    }

    // Et tomt Id er ikke tilladt
    [Fact]
    public void Add_Empty_Question_Id_Throws()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(Guid.Empty));
    }

    // Gruppens valg: et spørgsmål kan genbruges i flere quizzer
    [Fact]
    public void Same_Question_Can_Be_In_Two_Quizzes()
    {
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var sortering = Quiz.Create("Sortering");
        var genbrug = Quiz.Create("Genbrug");

        sortering.AddQuestion(question);
        genbrug.AddQuestion(question);

        Assert.True(sortering.ContainsQuestion(question.Id));
        Assert.True(genbrug.ContainsQuestion(question.Id));
    }

    // Spørgsmål kan fjernes fra quizzen
    [Fact]
    public void Remove_Question()
    {
        var quiz = Quiz.Create("Sortering");
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        quiz.AddQuestion(question);

        quiz.RemoveQuestion(question.Id);

        Assert.False(quiz.ContainsQuestion(question.Id));
    }

    // Kan ikke fjerne et spørgsmål der ikke er i quizzen
    [Fact]
    public void Remove_Unknown_Question_Throws()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(Guid.NewGuid()));
    }

    // En quiz kan først spilles når den har spørgsmål
    [Fact]
    public void CanBePlayed_Only_With_Questions()
    {
        var quiz = Quiz.Create("Sortering");
        Assert.False(quiz.CanBePlayed);

        quiz.AddQuestion(new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0));
        Assert.True(quiz.CanBePlayed);
    }

    // Quizzen starter uden koblinger til udstillinger
    [Fact]
    public void Add_Exhibition()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Empty(quiz.QuizExhibitions);
        Assert.Empty(quiz.ExhibitionIds);
    }

    // Udstillingskoblingerne kan kun læses udefra
    [Fact]
    public void Add_Same_Exhibition_Twice_Throws()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.IsType<System.Collections.ObjectModel.ReadOnlyCollection<QuizExhibition>>(quiz.QuizExhibitions);
    }

    // En ny quiz har ingen udstillings-id'er
    [Fact]
    public void Add_Empty_Exhibition_Id_Throws()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Empty(quiz.ExhibitionIds);
    }

    // Udstillingskoblinger er tomme, når quizzen oprettes
    [Fact]
    public void Remove_Exhibition()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Empty(quiz.QuizExhibitions);
    }
}
