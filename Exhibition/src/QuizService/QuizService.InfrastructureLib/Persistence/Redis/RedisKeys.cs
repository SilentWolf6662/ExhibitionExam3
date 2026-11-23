using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Fælles nøgle-format for Redis, så repository (skriv) og query handler (læs) bruger samme struktur.
/// En Quiz gemmes som et hash: "Quiz:{id}" med felterne Id og Title.
/// Alle Quiz-id'er ligger i et set: "Quizzes".
/// Et spørgsmål gemmes som et hash: "Question:{id}" med felterne Id, Context, CorrectAnswerId og AnswerOptions.
/// Alle spørgsmåls-id'er ligger i et set: "Questions".
/// </summary>

public static class RedisKeys
{
    public const string QuizIds = "Quizzes";

    public const string QuestionIds = "Questions";

    public const string AnswerOptionIds = "AnswerOptions";

    public const string PlayerIds = "Players";

    public static string Quiz(Guid id) => $"Quiz:{id}";

    public static string Question(Guid id) => $"Question:{id}";

    public static string AnswerOption(Guid id) => $"AnswerOption:{id}";

    public static string Player(Guid id) => $"Player: {id}";

    public static class QuizFields
    {
        public const string Id = "Id";
        public const string Title = "Title";
    }

    public static class QuestionFields
    {
        public const string Id = "Id";
        public const string Context = "Context";
        public const string CorrectAnswerId = "CorrectAnswerId";

        // Svarmulighederne gemmes som JSON: [{ "Id": ..., "Context": ..., "SortOrder": ... }]
        public const string AnswerOptions = "AnswerOptions";
    }

    public static class AnswerOptionFields
    {
        public const string Id = "Id";
        public const string Context = "Context";
    }
    public static class PlayerFields
    {
        public const string Id = "Id";
        public const string QuizId = "QuizId";
    }
}