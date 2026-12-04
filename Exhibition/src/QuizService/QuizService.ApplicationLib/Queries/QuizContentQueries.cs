using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;

namespace QuizService.ApplicationLib.Queries;

/// <summary>
/// Henter hele quizzen via repository, fordi domænet afgør hvad der er udgivet, og om der er ændringer siden
/// </summary>
public class QuizContentQueries(IQuizRepository quizzes) : IQuizContentQueries
{
    public async Task<IReadOnlyList<QuestionDto>?> GetPublishedQuestionsAsync(Guid quizId)
    {
        var quiz = await quizzes.GetByIdAsync(quizId);
        if (quiz is null || !quiz.IsPublished)
            return null;

        return quiz.VersionFor(isPreview: false).Questions.Select(ToDto).ToList();
    }

    public async Task<DraftStatusDto?> GetDraftStatusAsync(Guid quizId)
    {
        var quiz = await quizzes.GetByIdAsync(quizId);
        return quiz is null ? null : new DraftStatusDto(quiz.IsPublished, quiz.HasUnpublishedChanges);
    }

    private static QuestionDto ToDto(Question question) =>
        new(question.Id, question.Context, question.Explanation, question.CorrectAnswerId,
            question.AnswerOptions.Select(o => new AnswerOptionDto(o.Id, o.QuestionId, o.Context)).ToList());
}
