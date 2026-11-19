using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Fælles nøgle-format for Redis, så repository (skriv) og query handler (læs) bruger samme struktur.
/// En Quiz gemmes som et hash: "Quiz:{id}" med felterne Id og Title.
/// Alle Quiz-id'er ligger i et set: "Quizzer".
/// </summary>

public static class RedisKeys
{
    public const string QuizIds = "Quizzes";

    public const string QuestionIds = "Questions";

    public static string Quiz(Guid id) => $"Quiz:{id}";

    public static string Question(Guid id) => $"Question:{id}";

    public static class QuizFields
    {
        public const string Id = "Id";
        public const string Title = "Title";
    }

    public static class QuestionFields
    {
        public const string Id = "Id";
        public const string Context = "Context";
    }
}