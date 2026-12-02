namespace Exhibition.ContractsLib.Requests;

// Udstillingens farvetema på skærmen, fx "skov" eller "hav" (se KioskThemes i web-appen). Tomt = standard
public record ExhibitionThemeRequest(string? Theme);
