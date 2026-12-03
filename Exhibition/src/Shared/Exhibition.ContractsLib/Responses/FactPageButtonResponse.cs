namespace Exhibition.ContractsLib.Responses;

// Fakta-knappen en faktaside har på en udstillings startside (Slot 1 eller 2)
public record FactPageButtonResponse(Guid ExhibitionId, int Slot, string Text);
