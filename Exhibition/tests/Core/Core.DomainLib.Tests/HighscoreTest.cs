using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.ValueObjects;

namespace Core.DomainLib.Tests;

using Core.DomainLib.Entities;

// Tester reglerne for Highscore, som oprettes ud fra QuizCompletedEvent
public class HighscoreTest
{
    // Gyldig highscore gemmer alle værdier fra eventen
    [Fact]
    public void Create_Highscore()
    {
        var playerId = Guid.NewGuid();
        var quizId = Guid.NewGuid();
        var achievedAt = new DateTime(2026, 11, 17, 10, 0, 0, DateTimeKind.Utc);

        var highscore = new Highscore(playerId, quizId, 3, 4, achievedAt);

        Assert.Equal(playerId, highscore.Id); // Samme som PlayerId
        Assert.Equal(quizId, highscore.QuizId);
        Assert.Equal(3, highscore.CorrectAnswers);
        Assert.Equal(4, highscore.TotalQuestions);
        Assert.Equal(achievedAt, highscore.AchievedAt);
    }

    // Highscoren viser samme spillernummer som spilleren fik i QuizService
    [Fact]
    public void PlayerNumber_Is_Based_On_PlayerId()
    {
        var playerId = Guid.NewGuid();

        var highscore = new Highscore(playerId, Guid.NewGuid(), 1, 2, DateTime.UtcNow);

        Assert.Equal(PlayerNumber.From(playerId), highscore.PlayerNumber);
    }

    // Procent rigtige afrundes til hele procent (78,5 -> 79, se Highscore.CalculatePercentage)
    [Theory]
    [InlineData(4, 4, 100)]
    [InlineData(3, 4, 75)]
    [InlineData(1, 3, 33)]
    [InlineData(2, 3, 67)]
    [InlineData(0, 5, 0)]
    public void ScorePercentage_Is_Correct(int correctAnswers, int totalQuestions, int expected)
    {
        var highscore = new Highscore(Guid.NewGuid(), Guid.NewGuid(), correctAnswers, totalQuestions, DateTime.UtcNow);

        Assert.Equal(expected, highscore.ScorePercentage);
    }

    // Samme spiller giver samme Id
    [Fact]
    public void Same_Player_Gives_Same_Id()
    {
        // En dublet event fra Dapr giver samme Id, så den overskriver i stedet for at lave en ekstra
        var playerId = Guid.NewGuid();
        var quizId = Guid.NewGuid();

        var first = new Highscore(playerId, quizId, 2, 4, DateTime.UtcNow);
        var duplicate = new Highscore(playerId, quizId, 2, 4, DateTime.UtcNow);

        Assert.Equal(first.Id, duplicate.Id);
    }

    // Spiller-id er påkrævet
    [Fact]
    public void Create_Highscore_Without_PlayerId_Throws()
    {
        Assert.Throws<DomainException>(() => new Highscore(Guid.Empty, Guid.NewGuid(), 1, 2, DateTime.UtcNow));
    }

    // Quiz-id er påkrævet
    [Fact]
    public void Create_Highscore_Without_QuizId_Throws()
    {
        Assert.Throws<DomainException>(() => new Highscore(Guid.NewGuid(), Guid.Empty, 1, 2, DateTime.UtcNow));
    }

    // Scoren skal give mening
    [Theory]
    [InlineData(0, 0)]   // Ingen spørgsmål
    [InlineData(1, -1)]  // Negativt antal spørgsmål
    [InlineData(-1, 4)]  // Negativt antal rigtige
    [InlineData(5, 4)]   // Flere rigtige end spørgsmål
    public void Create_Highscore_With_Invalid_Score_Throws(int correctAnswers, int totalQuestions)
    {
        Assert.Throws<DomainException>(() =>
            new Highscore(Guid.NewGuid(), Guid.NewGuid(), correctAnswers, totalQuestions, DateTime.UtcNow));
    }
}
