using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;

namespace QuizService.DomainLib.Tests;

// QuizExhibition har en internal constructor, så den oprettes gennem Quiz
public class QuizExhibitionTest
{
    // Koblingen gemmer udstillingens Id
    [Fact]
    public void Create_QuizExhibition()
    {
        var quiz = new Quiz("Sortering");
        var exhibitionId = Guid.NewGuid();

        quiz.AddExhibition(exhibitionId);

        var quizExhibition = Assert.Single(quiz.QuizExhibitions);
        Assert.Equal(exhibitionId, quizExhibition.ExhibitionId);
    }

    // En quiz kan bruges i flere udstillinger
    [Fact]
    public void Quiz_Can_Belong_To_Several_Exhibitions()
    {
        var quiz = new Quiz("Sortering");
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        quiz.AddExhibition(first);
        quiz.AddExhibition(second);

        Assert.Equal([first, second], quiz.QuizExhibitions.Select(e => e.ExhibitionId));
    }

    // En udstilling kan have flere quizzer
    [Fact]
    public void Same_Exhibition_Can_Have_Several_Quizzes()
    {
        var exhibitionId = Guid.NewGuid();
        var sortering = new Quiz("Sortering");
        var genbrug = new Quiz("Genbrug");

        sortering.AddExhibition(exhibitionId);
        genbrug.AddExhibition(exhibitionId);

        Assert.Equal(exhibitionId, Assert.Single(sortering.QuizExhibitions).ExhibitionId);
        Assert.Equal(exhibitionId, Assert.Single(genbrug.QuizExhibitions).ExhibitionId);
    }

    // Koblingen fjernes sammen med udstillingen
    [Fact]
    public void Remove_Exhibition_Removes_QuizExhibition()
    {
        var quiz = new Quiz("Sortering");
        var exhibitionId = Guid.NewGuid();
        quiz.AddExhibition(exhibitionId);

        quiz.RemoveExhibition(exhibitionId);

        Assert.Empty(quiz.QuizExhibitions);
    }

    // Listen er read-only, så koblinger kun ændres gennem quizzen
    [Fact]
    public void QuizExhibitions_Cannot_Be_Changed_From_Outside()
    {
        var quiz = new Quiz("Sortering");

        Assert.IsType<ReadOnlyCollection<QuizExhibition>>(quiz.QuizExhibitions);
    }
}
