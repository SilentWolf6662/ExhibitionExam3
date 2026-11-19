using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;

namespace QuizService.DomainLib.Tests;

// Quiz viser sine spørgsmål som en skrivebeskyttet samling
public class QuizQuestionTest
{
    // Koblingen gemmer spørgsmålets Id og plads
    [Fact]
    public void Add_Question_Stores_Question()
    {
        var quiz = Quiz.Create("Sortering");
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);

        quiz.AddQuestion(question);

        Assert.Same(question, Assert.Single(quiz.questions));
    }

    // Spørgsmålene beholder den rækkefølge, de blev tilføjet i
    [Fact]
    public void Questions_Keep_Their_Order()
    {
        var quiz = Quiz.Create("Sortering");
        var first = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var second = new Question("Hvor skal glas hen?", ["Glas", "Plast"], 0);

        quiz.AddQuestion(first);
        quiz.AddQuestion(second);

        Assert.Equal([first, second], quiz.questions);
    }

    // Når et spørgsmål fjernes, fjernes det fra quizzen
    [Fact]
    public void Remove_Question_Removes_Question()
    {
        var quiz = Quiz.Create("Sortering");
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        quiz.AddQuestion(question);

        quiz.RemoveQuestion(question.Id);

        Assert.Empty(quiz.questions);
    }

    // Samlingen kan ikke ændres udefra
    [Fact]
    public void Questions_Cannot_Be_Changed_From_Outside()
    {
        var quiz = Quiz.Create("Sortering");

        Assert.IsType<ReadOnlyCollection<Question>>(quiz.questions);
    }
}
