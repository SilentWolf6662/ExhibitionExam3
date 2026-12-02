using Exhibition.ContractsLib.Demo;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Queries.Interfaces;

namespace FactService.Api.Extensions;

/// <summary>
/// Opretter demo-faktasider, når der ingen faktasider er (tom database), så alle i gruppen har de samme, meningsfulde data.
/// Rører aldrig eksisterende data. Slås fra med "Seed:DemoData": false.
/// Faktasiderne kobles til demo-udstillingerne fra Core (samme DemoIds) og får startsidens fakta-knapper
/// </summary>
public static class DemoDataSeed
{
    public static async Task SeedDemoDataAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Seed:DemoData", true))
            return;

        using var scope = app.Services.CreateScope();
        var queries = scope.ServiceProvider.GetRequiredService<IFactPageQueries>();

        if ((await queries.GetAllAsync()).Count > 0)
            return;

        var repository = scope.ServiceProvider.GetRequiredService<IFactPageRepository>();

        // Fakta-knap 1 på "Affaldets rejse". Billedet er Otto fra web-appens egne filer
        await repository.CreateAsync(Create("Mød Otto", DemoIds.WasteJourney, slot: 1, buttonText: "Mød Otto",
        [
            new("Hej, jeg er Otto!", "Jeg er Økolariets odder og din guide på skærmen. Jeg viser dig rundt og hjælper dig, hvis du er i tvivl."),
            new("Hvorfor en odder?", "Odderen lever ved rene søer og åer. Når odderen trives, er det et tegn på, at naturen har det godt."),
            new("Mit bedste råd", "Sortér dit affald. Så kan det blive til noget nyt i stedet for at blive brændt."),
        ],
        [
            new("Otto siger hej!", "/ottoOdder/OttoOdderWaving.svg"),
        ]));

        // Fakta-knap 2 på "Affaldets rejse"
        await repository.CreateAsync(Create("Hvad sker der med...?", DemoIds.WasteJourney, slot: 2, buttonText: "Hvad sker der med...?",
        [
            new("Plastflasken", "Den bliver vasket, kværnet til små flager og smeltet om. Plasten kan blive til nye flasker, kasser eller fleecetrøjer."),
            new("Glasset", "Glas bliver knust og smeltet om til nyt glas. Det kan genanvendes igen og igen uden at blive dårligere."),
            new("Madaffaldet", "Madaffald bliver til biogas, som giver strøm og varme. Resten bliver til gødning på markerne."),
            new("Dåsen", "Metal kan smeltes om og bruges igen mange gange. En dåse kan være en ny dåse igen efter kort tid."),
        ], []));

        // Fakta-knap 1 på "Klima i hverdagen"
        await repository.CreateAsync(Create("Gode klimatips", DemoIds.EverydayClimate, slot: 1, buttonText: "Gode klimatips",
        [
            new("Spis mere grønt", "Grøntsager, bønner og linser giver meget mindre CO₂ end oksekød. Prøv en grøn dag om ugen."),
            new("Sluk det, du ikke bruger", "Sluk lyset, når du går ud af et rum, og sluk for standby på tv og computer."),
            new("Cykel og gå", "Korte ture klares bedst på cykel eller til fods. Det er godt for klimaet og for dig."),
            new("Køb brugt", "Brugt tøj, legetøj og møbler sparer råvarer og energi, fordi der ikke skal laves noget nyt."),
        ],
        [
            new("Otto er klar til at cykle", "/ottoOdder/OttoOdderWalking.svg"),
        ]));

        app.Logger.LogInformation("Demo-data oprettet: 3 faktasider");
    }

    // Faktasiden bygges af domænet (samme regler som API'et), kobles til udstillingen og får en fakta-knap
    private static FactPage Create(string title, Guid exhibitionId, int slot, string buttonText,
        IReadOnlyList<NewFactBox> factBoxes, IReadOnlyList<NewMediaBox> mediaBoxes)
    {
        var page = FactPage.Create(title, factBoxes, mediaBoxes);
        page.LinkToExhibition(exhibitionId);
        page.SetExhibitionButton(exhibitionId, slot, buttonText);
        return page;
    }
}
