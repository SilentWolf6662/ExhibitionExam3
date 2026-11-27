using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;

namespace Core.Api.Extensions;

/// <summary>
/// Opretter den første administrator ved opstart.
/// Oprettelse af admins kræver login, så uden denne ville ingen kunne logge ind første gang.
/// </summary>
public static class AdministratorSeed
{
    /// <summary>
    /// Opretter admin ud fra "Admin:Username" og "Admin:Password", hvis brugernavnet ikke findes i forvejen.
    /// Findes den allerede, ændres intet (adgangskoden nulstilles ikke).
    /// Adgangskoden sættes af AppHost (secret parameter) eller i .env ved docker compose, aldrig i koden.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static async Task SeedFirstAdministratorAsync(this WebApplication app)
    {
        var username = app.Configuration["Admin:Username"];
        var password = app.Configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            app.Logger.LogWarning("Admin:Username eller Admin:Password mangler, så der oprettes ingen første administrator");
            return;
        }

        using var scope = app.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IAdministratorRepository>();

        // Brugernavne gemmes med små bogstaver
        if (await repository.GetByUsernameAsync(username.Trim().ToLowerInvariant()) is not null)
            return;

        // Samme handler som API'et, så reglerne (fx min. 8 tegn) og hashing er de samme.
        // Bryder adgangskoden reglerne, stopper opstarten med fejlen, så det opdages med det samme
        var create = scope.ServiceProvider.GetRequiredService<ICreateAdministratorHandler>();
        await create.HandleAsync(new AdministratorCreateCommand(username, password));

        app.Logger.LogInformation("Første administrator '{Username}' er oprettet", username);
    }
}
