using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Queries.Interfaces;
using Exhibition.ContractsLib.Demo;
// "Exhibition" er også et namespace, så klassen får et alias
using ExhibitionEntity = Core.DomainLib.Entities.Exhibition;

namespace Core.Api.Extensions;

/// <summary>
/// Opretter demo-udstillinger, når der ingen udstillinger er (tom database), så alle i gruppen
/// har de samme, meningsfulde data at teste med. Rører aldrig eksisterende data.
/// Slås fra med "Seed:DemoData": false. Quizzerne og faktasiderne oprettes af QuizService og FactService (samme DemoIds)
/// </summary>
public static class DemoDataSeed
{
    public static async Task SeedDemoDataAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Seed:DemoData", true))
            return;

        using var scope = app.Services.CreateScope();
        var queries = scope.ServiceProvider.GetRequiredService<IExhibitionQueries>();

        if ((await queries.GetAllAsync()).Count > 0)
            return;

        var exhibitions = scope.ServiceProvider.GetRequiredService<IExhibitionRepository>();
        await exhibitions.AddAsync(Create(DemoIds.WasteJourney, "Affaldets rejse",
            "Hvad sker der med det, vi smider ud? Sortér, genbrug og find ud af, hvor affaldet ender.", "skov"));
        await exhibitions.AddAsync(Create(DemoIds.EverydayClimate, "Klima i hverdagen",
            "Små valg derhjemme, der gør en stor forskel for klimaet.", "solnedgang"));
        await exhibitions.AddAsync(Create(DemoIds.WaterCycle, "Vandets kredsløb",
            "Fra regn og grundvand til vandhanen – og tilbage til naturen igen.", "hav"));

        app.Logger.LogInformation("Demo-data oprettet: 3 udstillinger (highscore-listerne starter tomme)");
    }

    // Udstillingen oprettes af domænet (titel-regler osv.), men får et fast id, så de andre services kan pege på den
    private static ExhibitionEntity Create(Guid id, string title, string description, string theme)
    {
        var exhibition = ExhibitionEntity.Create(title, description);
        exhibition.ChangeTheme(theme);
        typeof(ExhibitionEntity).GetProperty(nameof(ExhibitionEntity.Id))!.SetValue(exhibition, id);
        return exhibition;
    }
}
