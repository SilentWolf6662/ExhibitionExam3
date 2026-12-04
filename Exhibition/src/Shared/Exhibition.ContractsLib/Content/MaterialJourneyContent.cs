namespace Exhibition.ContractsLib.Content;

// En ting på siden "Hvad sker der med...?". Bruges både når indholdet hentes (GET) og gemmes (PUT)
public record MaterialJourneyContent(string Name, string Emoji, IReadOnlyList<JourneyLineContent> Lines);

// Én replik. Er Answers sat, er replikken et gættespørgsmål, og CorrectAnswer er pladsen i Answers for det rigtige svar
public record JourneyLineContent(string Text, string Emoji, string Pose, bool Mirrored,
                                 IReadOnlyList<string>? Answers, int CorrectAnswer, string? Explanation);
