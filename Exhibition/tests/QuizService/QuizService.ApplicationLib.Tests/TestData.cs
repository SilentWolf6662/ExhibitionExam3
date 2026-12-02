using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.ApplicationLib.Tests;

// Hjælpere til tests. Spørgsmål oprettes af Quiz, så de oprettes gennem en quiz
internal static class TestData
{
    // Spørgsmål hvor første svarmulighed (index 0) er den rigtige
    public static NewQuestion NewQuestion(string context = "Hvor skal pap hen?", params string[] answers) =>
        new(context, answers.Length == 0 ? ["Pap", "Rest"] : answers, 0);

    // Quiz med det mindste antal spørgsmål (2). Første svarmulighed er altid den rigtige
    public static Quiz CreateQuiz(string title = "Sortering") =>
        Quiz.Create(title, [NewQuestion(), NewQuestion("Hvor skal glas hen?", "Glas", "Plast")]);

    // Quiz med 3 spørgsmål, så et spørgsmål kan slettes
    public static Quiz CreateQuizWithThreeQuestions()
    {
        var quiz = CreateQuiz();
        quiz.AddQuestion(NewQuestion("Hvor skal metal hen?", "Metal", "Rest"));
        return quiz;
    }

    // Spørgsmål med 3 svarmuligheder, så en forkert svarmulighed kan slettes
    public static Question CreateQuestionWithThreeAnswers() =>
        CreateQuiz().AddQuestion(new NewQuestion("Hvor skal batterier hen?", ["Farligt affald", "Rest", "Pap"], 0));

    public static NewQuestionDto NewQuestionDto(string context = "Hvor skal pap hen?") =>
        new(context, ["Pap", "Rest"], 0);

    // Den rigtige og en forkert svarmulighed på et spørgsmål
    public static Guid CorrectAnswer(Question question) => question.CorrectAnswerId;

    public static Guid WrongAnswer(Question question) =>
        question.AnswerOptions.First(o => o.Id != question.CorrectAnswerId).Id;
}
