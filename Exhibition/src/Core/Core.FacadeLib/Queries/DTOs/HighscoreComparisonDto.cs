namespace Core.FacadeLib.Queries.DTOs;

// Gæstens resultat sammenlignet med alle gæster på samme quiz (se HighscoreComparison)
public record HighscoreComparisonDto(int TotalPlayers, int BetterThanPercentage, int AveragePercentage);
