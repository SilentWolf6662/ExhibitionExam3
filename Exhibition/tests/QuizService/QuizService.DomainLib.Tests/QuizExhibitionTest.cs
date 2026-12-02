using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// Quizzen viser sine udstillingskoblinger
public class QuizExhibitionTest
{
    // En ny quiz har ingen udstillingskoblinger
    [Fact]
    public void Create_QuizExhibition()
    {
        var quiz = CreateQuiz();

        Assert.Empty(quiz.QuizExhibitions);
        Assert.Empty(quiz.ExhibitionIds);
    }

    // En quiz kan høre til flere udstillinger
    [Fact]
    public void Quiz_Can_Belong_To_Several_Exhibitions()
    {
        var quiz = CreateQuiz();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();

        quiz.LinkToExhibition(a);
        quiz.LinkToExhibition(b);

        Assert.Equal(2, quiz.QuizExhibitions.Count);
        Assert.Contains(a, quiz.ExhibitionIds);
        Assert.Contains(b, quiz.ExhibitionIds);
    }

    // En udstilling kan have flere quizzer
    [Fact]
    public void Same_Exhibition_Can_Have_Several_Quizzes()
    {
        var exhibitionId = Guid.NewGuid();
        var sortering = CreateQuiz("Sortering");
        var genbrug = CreateQuiz("Genbrug");

        sortering.LinkToExhibition(exhibitionId);
        genbrug.LinkToExhibition(exhibitionId);

        Assert.NotEqual(sortering.Id, genbrug.Id);
        Assert.True(sortering.IsLinkedTo(exhibitionId));
        Assert.True(genbrug.IsLinkedTo(exhibitionId));
    }

    // Fjerner koblingen
    [Fact]
    public void Remove_Exhibition_Removes_QuizExhibition()
    {
        var quiz = CreateQuiz();
        var exhibitionId = Guid.NewGuid();
        quiz.LinkToExhibition(exhibitionId);

        quiz.UnlinkFromExhibition(exhibitionId);

        Assert.Empty(quiz.QuizExhibitions);
    }

    // Samlingen kan ikke ændres udefra
    [Fact]
    public void QuizExhibitions_Cannot_Be_Changed_From_Outside()
    {
        var quiz = CreateQuiz();

        Assert.IsType<ReadOnlyCollection<QuizExhibition>>(quiz.QuizExhibitions);
    }
}
