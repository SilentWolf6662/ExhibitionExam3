using QuizService.DomainLib.Entities;

namespace QuizService.DomainLib.Tests;

// PlayerAnswer har en internal constructor, så den oprettes gennem Player
public class PlayerAnswerTest
{
    // Svaret gemmer spørgsmål, valgt svar, resultat og tidspunkt
    [Fact]
    public void Create_PlayerAnswer()
    {
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var quiz = Quiz.Create("Sortering");
        quiz.AddQuestion(question);
        var player = new Player(quiz.Id);
        var chosen = question.AnswerOptions[1].Id;
        var before = DateTime.UtcNow;

        var answer = player.Answer(quiz, question, chosen);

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
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var quiz = Quiz.Create("Sortering");
        quiz.AddQuestion(question);
        var player = new Player(quiz.Id);
        var answer = player.Answer(quiz, question, question.AnswerOptions[0].Id);

        // Admin retter spørgsmålet bagefter, så det gamle svar ikke længere findes
        question.Update("Hvor skal pap hen?", ["Rest", "Pap"], 1);

        Assert.True(answer.IsCorrect); // Svaret blev bedømt da det blev givet
        Assert.Equal(1, player.CorrectAnswers);
    }
}
