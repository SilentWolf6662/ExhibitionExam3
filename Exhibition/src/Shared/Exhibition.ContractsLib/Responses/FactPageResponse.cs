namespace Exhibition.ContractsLib.Responses;

// Buttons: fakta-knapperne faktasiden har på udstillingernes startsider (se FactPageButtonResponse).
// ParentFactPageId: forsiden, hvis faktasiden er en underside (ellers null). IsPublished: false = kladde, kun admin ser den
public record FactPageResponse(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds, IReadOnlyList<FactPageButtonResponse>? Buttons = null,
                               Guid? ParentFactPageId = null, bool IsPublished = true);