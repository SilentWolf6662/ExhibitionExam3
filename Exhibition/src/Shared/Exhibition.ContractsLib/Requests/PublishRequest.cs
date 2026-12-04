namespace Exhibition.ContractsLib.Requests;

// Udgiv (true) eller gør til kladde (false). Bruges af faktasider og quizzer
public record PublishRequest(bool IsPublished);
