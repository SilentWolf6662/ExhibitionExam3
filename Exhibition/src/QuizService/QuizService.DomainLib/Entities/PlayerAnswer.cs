namespace QuizService.DomainLib.Entities;

// Et svar fra en gæst. Ændres aldrig når det først er givet
public class PlayerAnswer
{
    public Guid QuestionId { get; private set; }
    public Guid AnswerOptionId { get; private set; }
    public bool IsCorrect { get; private set; } // Gemmes, så gamle resultater ikke ændrer sig hvis spørgsmålet rettes
    public DateTime AnsweredAt { get; private set; }

    private PlayerAnswer() { } // Til EF Core

    // Kun Player må oprette svar
    internal PlayerAnswer(Guid questionId, Guid answerOptionId, bool isCorrect)
    {
        QuestionId = questionId;
        AnswerOptionId = answerOptionId;
        IsCorrect = isCorrect;
        AnsweredAt = DateTime.UtcNow;
    }
}