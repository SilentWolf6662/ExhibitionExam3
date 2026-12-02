namespace Exhibition.ContractsLib.Responses;

// Buttons: fakta-knapperne faktasiden har på udstillingernes startsider (se FactPageButtonResponse)
public record FactPageResponse(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds, IReadOnlyList<FactPageButtonResponse>? Buttons = null);