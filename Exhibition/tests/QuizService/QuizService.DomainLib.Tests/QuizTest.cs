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
        Assert.Equal(2, quiz.Questions.Count);
        Assert.All(quiz.Questions, q => Assert.Equal(quiz.Id, q.QuizId));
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
    public void Update_Quiz_Title()
    {
        var quiz = CreateQuiz();

        quiz.Update("Genbrug");

        Assert.Equal("Genbrug", quiz.Title);
    }

    // En fejlet omdøbning beholder den gamle titel
    [Fact]
    public void Update_Quiz_Without_Title_Throws_And_Keeps_Old()
    {
        var quiz = CreateQuiz();

        Assert.Throws<DomainException>(() => quiz.Update(""));
        Assert.Equal("Sortering", quiz.Title);
    }

    // Spørgsmål kan tilføjes
    [Fact]
    public void Add_Question()
    {
        var quiz = CreateQuiz();

        var question = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        Assert.Equal(3, quiz.Questions.Count);
        Assert.Same(question, quiz.Questions[^1]);
        Assert.True(quiz.ContainsQuestion(question.Id));
    }

    // Spørgsmålene stilles i den rækkefølge de blev tilføjet
    [Fact]
    public void Questions_Keep_Their_Order()
    {
        var quiz = CreateQuiz();
        var third = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));
        var fourth = quiz.AddQuestion(NewQuestionData("Hvor skal papir hen?", "Papir", "Rest"));

        Assert.Equal([third.Id, fourth.Id], quiz.Questions.Skip(2).Select(q => q.Id));
    }

    // Nyt spørgsmål kommer sidst, også efter et er fjernet
    [Fact]
    public void New_Question_Comes_Last_After_Remove()
    {
        var quiz = CreateQuiz();
        var first = quiz.Questions[0];
        var second = quiz.Questions[1];
        var third = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        quiz.RemoveQuestion(first.Id);
        var fourth = quiz.AddQuestion(NewQuestionData("Hvor skal papir hen?", "Papir", "Rest"));

        Assert.Equal([second.Id, third.Id, fourth.Id], quiz.Questions.Select(q => q.Id));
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
        Assert.Equal(2, quiz.Questions.Count);
    }

    // Quizzen må ikke komme under minimum
    [Fact]
    public void Remove_Question_Below_Minimum_Throws()
    {
        var quiz = CreateQuiz();
        var id = quiz.Questions[0].Id;

        Assert.Throws<DomainException>(() => quiz.RemoveQuestion(id));
        Assert.Equal(2, quiz.Questions.Count);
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

        Assert.Same(quiz.Questions[0], quiz.GetQuestion(quiz.Questions[0].Id));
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

    // En ny quiz er en kladde, så gæsterne ikke ser den, før admin udgiver den
    [Fact]
    public void New_Quiz_Is_A_Draft()
    {
        Assert.False(CreateQuiz("Sortering").IsPublished);
    }

    [Fact]
    public void Publish_And_Unpublish_Change_The_State()
    {
        var quiz = CreateQuiz("Sortering");

        quiz.Publish();
        Assert.True(quiz.IsPublished);

        quiz.Unpublish();
        Assert.False(quiz.IsPublished);
    }

    // ---------- Kladde og udgivet udgave ----------

    // Rettelser efter udgivelse ses ikke af gæsterne, før quizzen udgives igen
    [Fact]
    public void Changes_After_Publish_Are_A_Draft()
    {
        var quiz = CreateQuiz("Sortering");
        quiz.Publish();

        quiz.Update("Ny titel");

        Assert.True(quiz.HasUnpublishedChanges);
        Assert.Equal("Sortering", quiz.VersionFor(isPreview: false).Title);
        Assert.Equal("Ny titel", quiz.VersionFor(isPreview: true).Title);
    }

    [Fact]
    public void Publish_Again_Shows_The_Changes()
    {
        var quiz = CreateQuiz("Sortering");
        quiz.Publish();
        quiz.Update("Ny titel");

        quiz.Publish();

        Assert.False(quiz.HasUnpublishedChanges);
        Assert.Equal("Ny titel", quiz.VersionFor(isPreview: false).Title);
    }

    // Gæster bedømmes efter den udgivne udgave, også når et spørgsmål er rettet i kladden
    [Fact]
    public void Guests_Answer_The_Published_Question()
    {
        var quiz = CreateQuiz("Sortering");
        var question = quiz.Questions[0];
        var publishedCorrect = question.CorrectAnswerId;
        quiz.Publish();

        question.Update("Nyt spørgsmål?", ["A", "B"], 1, "Vidste du, at noget nyt er sket?");

        var published = quiz.VersionFor(isPreview: false).GetQuestion(question.Id);
        Assert.True(published.IsCorrect(publishedCorrect));
        Assert.NotEqual("Nyt spørgsmål?", published.Context);
    }

    // Kassér: titel, spørgsmål og svar bliver som den udgivne udgave igen
    [Fact]
    public void Discard_Restores_The_Published_Version()
    {
        var quiz = CreateQuiz("Sortering");
        var question = quiz.Questions[0];
        var context = question.Context;
        quiz.Publish();
        quiz.Update("Ny titel");
        question.Update("Nyt spørgsmål?", ["A", "B"], 1, "Vidste du, at noget nyt er sket?");
        quiz.AddQuestion(NewQuestionData("Ekstra?", "Ja", "Nej"));

        var restored = quiz.DiscardChanges();

        Assert.False(quiz.HasUnpublishedChanges);
        Assert.Equal("Sortering", quiz.Title);
        Assert.Equal(2, quiz.Questions.Count);
        Assert.Equal(context, quiz.GetQuestion(question.Id).Context);
        Assert.Equal(2, restored.Count);
    }

    [Fact]
    public void Discard_Without_Published_Version_Throws()
    {
        Assert.Throws<DomainException>(() => CreateQuiz().DiscardChanges());
    }

    // En kladde kan ikke spilles af gæster, kun forhåndsvises af admin
    [Fact]
    public void Guests_Cannot_Play_A_Draft()
    {
        var quiz = CreateQuiz();

        Assert.Throws<DomainException>(() => quiz.VersionFor(isPreview: false));
        Assert.Same(quiz, quiz.VersionFor(isPreview: true));
    }
}
