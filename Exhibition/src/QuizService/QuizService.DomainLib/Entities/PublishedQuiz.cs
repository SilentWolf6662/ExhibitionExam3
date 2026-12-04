namespace QuizService.DomainLib.Entities;

// Den udgivne udgave af en quiz: det gæsterne ser og bliver bedømt efter, indtil admin udgiver igen.
// Admin retter i selve quizzen (kladden), så gæsterne ikke ser halve ændringer
public record PublishedQuiz(string Title, IReadOnlyList<PublishedQuestion> Questions)
{
    // Samme indhold (tekster, rigtigt svar og rækkefølge). Id'er tæller ikke med,
    // fordi en rettelse af et spørgsmål giver svarmulighederne nye id'er
    public bool HasSameContentAs(PublishedQuiz other) =>
        Title == other.Title
        && Questions.Count == other.Questions.Count
        && Questions.Zip(other.Questions).All(pair => pair.First.HasSameContentAs(pair.Second));
}

public record PublishedQuestion(Guid Id, string Context, string Explanation, Guid CorrectAnswerId,
                                IReadOnlyList<PublishedAnswerOption> AnswerOptions)
{
    private int CorrectIndex => AnswerOptions.Select(o => o.Id).ToList().IndexOf(CorrectAnswerId);

    public bool HasSameContentAs(PublishedQuestion other) =>
        Context == other.Context
        && Explanation == other.Explanation
        && CorrectIndex == other.CorrectIndex
        && AnswerOptions.Select(o => o.Context).SequenceEqual(other.AnswerOptions.Select(o => o.Context));
}

public record PublishedAnswerOption(Guid Id, string Context);
