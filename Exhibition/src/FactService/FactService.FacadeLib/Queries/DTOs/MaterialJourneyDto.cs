namespace FactService.FacadeLib.Queries.DTOs
{
    // En ting på siden "Hvad sker der med...?" og Ottos replikker om den
    public record MaterialJourneyDto(string Name, string Emoji, IReadOnlyList<JourneyLineDto> Lines);

    // Er Answers sat, er replikken et gættespørgsmål. CorrectAnswer er pladsen i Answers
    public record JourneyLineDto(string Text, string Emoji, string Pose, bool Mirrored,
                                 IReadOnlyList<string>? Answers, int CorrectAnswer, string? Explanation);
}
