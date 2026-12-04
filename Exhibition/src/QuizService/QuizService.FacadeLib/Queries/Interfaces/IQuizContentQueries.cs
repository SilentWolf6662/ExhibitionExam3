using QuizService.FacadeLib.Queries.DTOs;

namespace QuizService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Læsninger der skal kende forskel på kladden og den udgivne udgave af en quiz
/// </summary>
public interface IQuizContentQueries
{
    // Spørgsmålene i den udgave gæsterne ser. null hvis quizzen ikke findes eller ikke er udgivet
    Task<IReadOnlyList<QuestionDto>?> GetPublishedQuestionsAsync(Guid quizId);

    // null hvis quizzen ikke findes
    Task<DraftStatusDto?> GetDraftStatusAsync(Guid quizId);
}
