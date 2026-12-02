namespace Core.FacadeLib.Commands.DTOs;

// Resultatet af et login: selve JWT'en og hvornår den udløber (UTC)
public record LoginResultDto(string Token, DateTime ExpiresAt);
