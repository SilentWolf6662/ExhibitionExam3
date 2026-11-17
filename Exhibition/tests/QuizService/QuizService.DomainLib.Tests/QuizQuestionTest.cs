using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;

namespace QuizService.DomainLib.Tests;

// QuizQuestion har en internal constructor, så den oprettes gennem Quiz
public class QuizQuestionTest
{
    // Koblingen gemmer spørgsmålets Id og plads
    [Fact]
    public void Create_QuizQuestion()
    {
        var quiz = new Quiz("Sortering");
        var questionId = Guid.NewGuid();

        quiz.AddQuestion(questionId);

        var quizQuestion = Assert.Single(quiz.QuizQuestions);
        Assert.Equal(questionId, quizQuestion.QuestionId);
        Assert.Equal(0, quizQuestion.SortOrder);
    }

    // Hvert nyt spørgsmål får næste plads
    [Fact]
    public void SortOrder_Counts_Up()
    {
        var quiz = new Quiz("Sortering");

        quiz.AddQuestion(Guid.NewGuid());
        quiz.AddQuestion(Guid.NewGuid());
        quiz.AddQuestion(Guid.NewGuid());

        Assert.Equal([0, 1, 2], quiz.QuizQuestions.Select(q => q.SortOrder));
    }

    // En fjernet plads bruges ikke igen
    [Fact]
    public void SortOrder_Is_Not_Reused_After_Remove()
    {
        // Ellers kunne to spørgsmål få samme plads i rækkefølgen
        var quiz = new Quiz("Sortering");
        var first = Guid.NewGuid();
        quiz.AddQuestion(first);
        quiz.AddQuestion(Guid.NewGuid());

        quiz.RemoveQuestion(first);
        quiz.AddQuestion(Guid.NewGuid());

        Assert.Equal([1, 2], quiz.QuizQuestions.Select(q => q.SortOrder));
    }

    // Koblingen fjernes sammen med spørgsmålet
    [Fact]
    public void Remove_Question_Removes_QuizQuestion()
    {
        var quiz = new Quiz("Sortering");
        var questionId = Guid.NewGuid();
        quiz.AddQuestion(questionId);

        quiz.RemoveQuestion(questionId);

        Assert.Empty(quiz.QuizQuestions);
    }

    // Listen er read-only, så koblinger kun ændres gennem quizzen
    [Fact]
    public void QuizQuestions_Cannot_Be_Changed_From_Outside()
    {
        var quiz = new Quiz("Sortering");

        Assert.IsType<ReadOnlyCollection<QuizQuestion>>(quiz.QuizQuestions);
    }
}
