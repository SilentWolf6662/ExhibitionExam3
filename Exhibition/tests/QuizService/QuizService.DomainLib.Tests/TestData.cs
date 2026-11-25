using QuizService.DomainLib.Entities;

namespace QuizService.DomainLib.Tests;

// Hjælpere til tests. Spørgsmål oprettes af Quiz, så de oprettes gennem en quiz
internal static class TestData
{
    public static NewQuestion NewQuestionData(string context = "Hvor skal pap hen?", params string[] answers) =>
        new(context, answers.Length == 0 ? ["Pap", "Rest"] : answers, 0);

    // Quiz med de to mindst krævede spørgsmål, hvor første svarmulighed er den rigtige
    public static Quiz CreateQuiz(string title = "Sortering") =>
        Quiz.Create(title, [NewQuestionData(), NewQuestionData("Hvor skal glas hen?", "Glas", "Plast")]);

    // Question har en internal constructor, så den oprettes gennem en quiz
    public static Question CreateQuestion(string context, IReadOnlyList<string> answers, int correct)
    {
        var quiz = CreateQuiz();
        return quiz.AddQuestion(new NewQuestion(context, answers, correct));
    }
}
