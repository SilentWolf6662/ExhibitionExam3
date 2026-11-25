using Exhibition.SharedKernelLib.Exceptions;
using QuizService.DomainLib.Entities;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// Tester reglerne for Quiz
public class QuizTest
{
    // Ny quiz starter med sine spørgsmål og uden udstillinger
    [Fact]
    public void Create_Quiz()
    {
        var quiz = Quiz.Create("  Sortering  ", [NewQuestionData(), NewQuestionData("Hvor skal glas hen?", "Glas", "Plast")]);

        Assert.NotEqual(Guid.Empty, quiz.Id);
        Assert.Equal("Sortering", quiz.Title);
        Assert.Equal(2, quiz.questions.Count);
        Assert.All(quiz.questions, q => Assert.Equal(quiz.Id, q.QuizId));
        Assert.Empty(quiz.ExhibitionIds);
    }

    // Titel er påkrævet
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_Quiz_Without_Title_Throws(string? title)
    {
        Assert.Throws<DomainException>(() => CreateQuiz(title!));
    }

    // Mindst 2 spørgsmål
    [Fact]
    public void Create_Quiz_With_Too_Few_Questions_Throws()
    {
        Assert.Throws<DomainException>(() => Quiz.Create("Sortering", [NewQuestionData()]));
        Assert.Throws<DomainException>(() => Quiz.Create("Sortering", []));
    }

    // Admin kan omdøbe quizzen
    [Fact]
    public void Rename_Quiz()
    {
        var quiz = CreateQuiz();

        quiz.Rename("Genbrug");

        Assert.Equal("Genbrug", quiz.Title);
    }

    // En fejlet omdøbning beholder den gamle titel
    [Fact]
    public void Rename_Quiz_Without_Title_Throws_And_Keeps_Old()
    {
        var quiz = CreateQuiz();

        Assert.Throws<DomainException>(() => quiz.Rename(""));
        Assert.Equal("Sortering", quiz.Title);
    }

    // Spørgsmål kan tilføjes
    [Fact]
    public void Add_Question()
    {
        var quiz = CreateQuiz();

        var question = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        Assert.Equal(3, quiz.questions.Count);
        Assert.Same(question, quiz.questions[^1]);
        Assert.True(quiz.ContainsQuestion(question.Id));
    }

    // Spørgsmålene stilles i den rækkefølge de blev tilføjet
    [Fact]
    public void Questions_Keep_Their_Order()
    {
        var quiz = CreateQuiz();
        var third = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));
        var fourth = quiz.AddQuestion(NewQuestionData("Hvor skal papir hen?", "Papir", "Rest"));

        Assert.Equal([third.Id, fourth.Id], quiz.questions.Skip(2).Select(q => q.Id));
    }

    // Nyt spørgsmål kommer sidst, også efter et er fjernet
    [Fact]
    public void New_Question_Comes_Last_After_Remove()
    {
        var quiz = CreateQuiz();
        var first = quiz.questions[0];
        var second = quiz.questions[1];
        var third = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        quiz.RemoveQuestion(first.Id);
        var fourth = quiz.AddQuestion(NewQuestionData("Hvor skal papir hen?", "Papir", "Rest"));

        Assert.Equal([second.Id, third.Id, fourth.Id], quiz.questions.Select(q => q.Id));
    }

    // Et tomt Id findes ikke i quizzen
    [Fact]
    public void Remove_Empty_Question_Id_Throws()
    {
        var quiz = CreateQuiz();

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(Guid.Empty));
    }

    // Spørgsmål kan fjernes fra quizzen, så længe der er mindst 2 tilbage
    [Fact]
    public void Remove_Question()
    {
        var quiz = CreateQuiz();
        var extra = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        quiz.RemoveQuestion(extra.Id);

        Assert.False(quiz.ContainsQuestion(extra.Id));
        Assert.Equal(2, quiz.questions.Count);
    }

    // Quizzen må ikke komme under minimum
    [Fact]
    public void Remove_Question_Below_Minimum_Throws()
    {
        var quiz = CreateQuiz();
        var id = quiz.questions[0].Id;

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(id));
        Assert.Equal(2, quiz.questions.Count);
    }

    // Kan ikke fjerne et spørgsmål der ikke er i quizzen
    [Fact]
    public void Remove_Unknown_Question_Throws()
    {
        var quiz = CreateQuiz();

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(Guid.NewGuid()));
    }

    // GetQuestion finder spørgsmålet eller kaster
    [Fact]
    public void GetQuestion()
    {
        var quiz = CreateQuiz();

        Assert.Same(quiz.questions[0], quiz.GetQuestion(quiz.questions[0].Id));
        Assert.Throws<DomainException>(() => quiz.GetQuestion(Guid.NewGuid()));
    }

    // En quiz oprettes altid med spørgsmål, så den kan spilles
    [Fact]
    public void CanBePlayed()
    {
        Assert.True(CreateQuiz().CanBePlayed);
    }

    // Quizzen kan kobles til og fra en udstilling
    [Fact]
    public void Link_And_Unlink_Exhibition()
    {
        var quiz = CreateQuiz();
        var exhibitionId = Guid.NewGuid();

        quiz.LinkToExhibition(exhibitionId);
        Assert.True(quiz.IsLinkedTo(exhibitionId));
        Assert.Equal([exhibitionId], quiz.ExhibitionIds);

        quiz.UnlinkFromExhibition(exhibitionId);
        Assert.False(quiz.IsLinkedTo(exhibitionId));
    }

    // Samme udstilling kan ikke kobles to gange
    [Fact]
    public void Link_Same_Exhibition_Twice_Throws()
    {
        var quiz = CreateQuiz();
        var exhibitionId = Guid.NewGuid();
        quiz.LinkToExhibition(exhibitionId);

        Assert.Throws<DomainException>(() => quiz.LinkToExhibition(exhibitionId));
    }

    // Tomt udstillings-id er ikke tilladt
    [Fact]
    public void Link_Empty_Exhibition_Id_Throws()
    {
        Assert.Throws<DomainException>(() => CreateQuiz().LinkToExhibition(Guid.Empty));
    }

    // Kan ikke fjerne en kobling der ikke findes
    [Fact]
    public void Unlink_Unknown_Exhibition_Throws()
    {
        Assert.Throws<DomainException>(() => CreateQuiz().UnlinkFromExhibition(Guid.NewGuid()));
    }
}
