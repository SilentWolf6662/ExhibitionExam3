namespace Exhibition.ContractsLib.Requests;

// Hvilken fakta-knap (1 eller 2) på udstillingens startside der åbner faktasiden, og knappens tekst. Slot = null fjerner knappen
public record FactPageButtonRequest(int? Slot, string? Text);
