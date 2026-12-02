namespace Exhibition.ContractsLib.Responses;

// Theme: farvetemaet skærmen bruger for udstillingen (null hos ældre data = standard)
public record ExhibitionResponse(Guid Id, string Title, string Description, string? Theme = null);