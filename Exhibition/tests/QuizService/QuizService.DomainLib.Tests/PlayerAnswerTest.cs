using QuizService.DomainLib.Entities;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// PlayerAnswer har en internal constructor, så den oprettes gennem Player
public class PlayerAnswerTest
{
    // Svaret gemmer spørgsmål, valgt svar, resultat og tidspunkt
    [Fact]
    public void Create_PlayerAnswer()
    {
        var quiz = CreateQuiz();
        var question = quiz.Questions[0];
        var player = new Player(quiz);
        var chosen = question.AnswerOptions[1].Id;
        var before = DateTime.UtcNow;

        var answer = player.Answer(quiz, question.Id, chosen);

        Assert.Equal(question.Id, answer.QuestionId);
        Assert.Equal(chosen, answer.AnswerOptionId);
        Assert.False(answer.IsCorrect);
        Assert.InRange(answer.AnsweredAt, before, DateTime.UtcNow);
        Assert.Same(answer, player.Answers.Single());
    }

    // Resultatet ændrer sig ikke, hvis spørgsmålet rettes bagefter
    [Fact]
    public void PlayerAnswer_Keeps_Result_When_Question_Is_Changed()
    {
        var quiz = CreateQuiz();
        var question = quiz.Questions[0];
        var player = new Player(quiz);
        var answer = player.Answer(quiz, question.Id, question.AnswerOptions[0].Id);

        // Admin retter spørgsmålet bagefter, så det gamle svar ikke længere findes
        question.Update("Hvor skal pap hen?", ["Rest", "Pap"], 1, Explanation);

        Assert.True(answer.IsCorrect);
        Assert.Equal(1, player.CorrectAnswers);
    }
}
