using QuizService.DomainLib.Entities;
using System.Collections.ObjectModel;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// Quiz viser sine spørgsmål som en skrivebeskyttet samling
public class QuizQuestionTest
{
    // Spørgsmålet oprettes af quizzen og gemmer quizzens Id
    [Fact]
    public void Add_Question_Stores_Question()
    {
        var quiz = CreateQuiz();

        var question = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        Assert.Contains(question, quiz.questions);
        Assert.Equal(quiz.Id, question.QuizId);
    }

    // Spørgsmålene beholder den rækkefølge, de blev oprettet i
    [Fact]
    public void Questions_Keep_Their_Order()
    {
        var quiz = Quiz.Create("Sortering", [NewQuestionData(), NewQuestionData("Hvor skal glas hen?", "Glas", "Plast")]);

        Assert.Equal(["Hvor skal pap hen?", "Hvor skal glas hen?"], quiz.questions.Select(q => q.Context));
    }

    // Når et spørgsmål fjernes, fjernes det fra quizzen
    [Fact]
    public void Remove_Question_Removes_Question()
    {
        var quiz = CreateQuiz();
        var extra = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        quiz.RemoveQuestion(extra.Id);

        Assert.DoesNotContain(extra, quiz.questions);
    }

    // Samlingen kan ikke ændres udefra
    [Fact]
    public void Questions_Cannot_Be_Changed_From_Outside()
    {
        var quiz = CreateQuiz();

        Assert.IsType<ReadOnlyCollection<Question>>(quiz.questions);
    }
}
