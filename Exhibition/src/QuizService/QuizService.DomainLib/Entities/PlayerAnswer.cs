namespace QuizService.DomainLib.Entities;

public class PlayerAnswer
{
    public Guid QuestionId { get; private set; }
    public Guid AnswerOptionId { get; private set; }
    public bool IsCorrect { get; private set; }
    public DateTime AnsweredAt { get; private set; }

    private PlayerAnswer() { } // Til EF Core

    internal PlayerAnswer(Guid questionId, Guid answerOptionId, bool isCorrect)
    {
        QuestionId = questionId;
        AnswerOptionId = answerOptionId;
        IsCorrect = isCorrect;
        AnsweredAt = DateTime.UtcNow;
    }
}