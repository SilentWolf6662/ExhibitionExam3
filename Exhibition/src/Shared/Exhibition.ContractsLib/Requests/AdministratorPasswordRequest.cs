namespace Shared.Exhibition.ContractsLib.Requests;

// Ny adgangskode til en administrator (mindst 8 tegn)
public record AdministratorPasswordRequest(string Password);
