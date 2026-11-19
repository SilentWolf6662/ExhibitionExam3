using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;

namespace QuizService.DomainLib.Tests;

// Quizzen viser sine udstillingskoblinger
public class QuizExhibitionTest
{
    // En ny quiz har ingen udstillingskoblinger
    [Fact]
    public void Create_QuizExhibition()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Empty(quiz.QuizExhibitions);
        Assert.Empty(quiz.ExhibitionIds);
    }

    // En nyoprettet quiz har ingen udstillingskoblinger
    [Fact]
    public void Quiz_Can_Belong_To_Several_Exhibitions()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Empty(quiz.QuizExhibitions);
    }

    // Forskellige quizzer har hver deres udstillingssamling
    [Fact]
    public void Same_Exhibition_Can_Have_Several_Quizzes()
    {
        var sortering = Quiz.Create("Sortering");
        var genbrug = Quiz.Create("Genbrug");

        Assert.NotEqual(sortering.Id, genbrug.Id);
        Assert.Empty(sortering.QuizExhibitions);
        Assert.Empty(genbrug.QuizExhibitions);
    }

    // En ny quiz har ingen udstillingskoblinger, der kan fjernes
    [Fact]
    public void Remove_Exhibition_Removes_QuizExhibition()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.Empty(quiz.QuizExhibitions);
    }

    // Samlingen kan ikke ændres udefra
    [Fact]
    public void QuizExhibitions_Cannot_Be_Changed_From_Outside()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.IsType<ReadOnlyCollection<QuizExhibition>>(quiz.QuizExhibitions);
    }
}
