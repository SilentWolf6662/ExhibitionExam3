namespace Core.FacadeLib.Commands.DTOs;

// Skifter udstillingens farvetema på skærmen
public record ExhibitionThemeCommand(Guid Id, string? Theme);
