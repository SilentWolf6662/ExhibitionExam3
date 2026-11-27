namespace Exhibition.ContractsLib.Events;

// Sendes af QuizService, når en spiller har besvaret alle spørgsmål. Core laver highscoren ud fra den
public record QuizCompletedEvent(Guid PlayerId, Guid QuizId, int CorrectAnswers, int TotalQuestions, DateTime CompletedAt);