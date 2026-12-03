namespace Core.FacadeLib.Queries.DTOs;

// Uden adgangskode-hash, så det kan sendes til admin-siderne
public record AdministratorDto(Guid Id, string Username);
