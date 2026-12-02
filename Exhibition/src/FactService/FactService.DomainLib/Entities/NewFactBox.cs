namespace FactService.DomainLib.Entities;

// Data til et nyt spørgsmål. Selve FactBox oprettes af FactPage
public record NewFactBox(string Title, string Content);
