using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

/// <summary>
/// En ting, Otto fortæller historien om på siden "Hvad sker der med...?", fx Dåsen
/// </summary>
public record MaterialJourney
{
    public const int MaxLines = 15;

    public string Name { get; }
    public string Emoji { get; }
    public IReadOnlyList<JourneyLine> Lines { get; }

    public MaterialJourney(string name, string emoji, IReadOnlyList<JourneyLine> lines)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("En ting skal have et navn");

        Name = name.Trim();

        if (string.IsNullOrWhiteSpace(emoji))
            throw new DomainException($"\"{Name}\" skal have en emoji");

        Emoji = emoji.Trim();

        if (lines is null || lines.Count == 0)
            throw new DomainException($"\"{Name}\" skal have mindst én replik");

        if (lines.Count > MaxLines)
            throw new DomainException($"\"{Name}\" kan højst have {MaxLines} replikker");

        Lines = lines;
    }
}

/// <summary>
/// Én replik i Ottos historie. Har den svar, er den et gættespørgsmål:
/// CorrectAnswer er pladsen i Answers for det rigtige svar, og Explanation er Ottos forklaring bagefter.
/// Et svar starter med en emoji (fx "🧲 En magnet"), som siden viser, når der er svaret
/// </summary>
public record JourneyLine
{
    public const int MinAnswers = 2;
    public const int MaxAnswers = 4;

    public string Text { get; }
    public string Emoji { get; }
    public string Pose { get; }
    public bool Mirrored { get; }
    public IReadOnlyList<string>? Answers { get; }
    public int CorrectAnswer { get; }
    public string? Explanation { get; }

    public JourneyLine(string text, string emoji, string pose, bool mirrored,
                       IReadOnlyList<string>? answers, int correctAnswer, string? explanation)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("En replik skal have en tekst");

        Text = text.Trim();

        if (string.IsNullOrWhiteSpace(emoji))
            throw new DomainException("En replik skal have en emoji");

        Emoji = emoji.Trim();
        Pose = OttoPoses.Validate(pose);
        Mirrored = mirrored;

        // Ingen svar = almindelig replik
        if (answers is null || answers.Count == 0)
            return;

        if (answers.Count is < MinAnswers or > MaxAnswers)
            throw new DomainException($"Et spørgsmål skal have {MinAnswers} til {MaxAnswers} svar");

        if (answers.Any(string.IsNullOrWhiteSpace))
            throw new DomainException("Et svar må ikke være tomt");

        if (correctAnswer < 0 || correctAnswer >= answers.Count)
            throw new DomainException("Vælg hvilket svar der er det rigtige");

        if (string.IsNullOrWhiteSpace(explanation))
            throw new DomainException("Et spørgsmål skal have en forklaring, som Otto siger efter svaret");

        Answers = answers.Select(a => a.Trim()).ToList();
        CorrectAnswer = correctAnswer;
        Explanation = explanation.Trim();
    }
}
