namespace Exhibition.ContractsLib.Responses;

// Gæstens resultat sammenlignet med alle gæster på samme quiz, som Core.Api sender det
public record HighscoreComparisonResponse(int TotalPlayers, int BetterThanPercentage, int AveragePercentage);
