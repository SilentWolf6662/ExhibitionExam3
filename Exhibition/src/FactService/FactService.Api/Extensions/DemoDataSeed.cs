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

        // Fakta-knap 1 på "Affaldets rejse": RessourceCenter Vejle (RCV), hvor Otto Odder er maskot på Læringsbroen.
        // Forsiden fortæller, hvor man finder Otto, og gæsten vælger et af RCV's fire tilbud (undersider).
        // Fakta og billeder fra Vejle Kommune (december 2026):
        // https://www.vejle.dk/da/service-og-selvbetjening/borger/affald-og-genbrug/genbrugspladser/ressourcecenter-vejle-rcv/
        var rcv = Create("Mød Otto på RCV", DemoIds.WasteJourney, slot: 1, buttonText: "Mød Otto på RCV",
        [
            new("Hej, jeg er Otto Odder!", "Jeg er maskot på Læringsbroen på RessourceCenter Vejle. Find mit skilt ved trappen, og gå op ad trappen."),
            new("Tag med på skattejagt", "Scan QR-koden ved indgangen og hent appen Genbrugskarrusellen. Så viser jeg dig rundt med historier og quizzer."),
            new("Besøg RCV", "Voervej 12, 7120 Vejle Ø. Åbent hverdage 7-18, weekend og helligdage 9-18. Vælg et tilbud herunder."),
        ],
        [
            new("Ottos skilt ved trappen op til Læringsbroen (foto: Vejle Kommune)",
                "https://www.vejle.dk/media/uychm0bs/otto-foto-til-artikel.png?width=1300&height=635&v=1dd5a36506b5c50&rmode=crop&autoorient=true&format=webp&quality=80"),
        ]);
        await repository.CreateAsync(rcv);

        await CreateSubpageAsync(repository, rcv, "Læringsbroen",
        [
            new("Kig ned i affaldet", "En gangbro i første sals højde rundt om hele RCV. Herfra ser du ned i hallerne, hvor affaldet bliver sorteret."),
            new("Godt at vide", "Gratis for både børn og voksne. Hent appen Genbrugskarrusellen og vælg ruten for de mindste eller for voksne og større børn."),
        ],
        [
            new("Læringsbroen på RCV (foto: Vejle Kommune)", "https://www.vejle.dk/media/14hkygpj/image.jpeg"),
        ]);

        await CreateSubpageAsync(repository, rcv, "Laboratoriet",
        [
            new("Reparér i stedet for at smide ud", "Et kreativt værksted, hvor du kan reparere eller upcycle dine ting i stedet for at købe nyt."),
            new("Godt at vide", "Gratis og åbent for alle i RCV's åbningstid. Der er værktøj, symaskiner og hobbyudstyr. Tag dit eget projekt med."),
        ],
        [
            new("I værkstedet (foto: Vejle Kommune)", "https://www.vejle.dk/media/aiiia5qq/c19e658c.jpg"),
            new("Laboratoriet udefra (foto: Vejle Kommune)", "https://www.vejle.dk/media/oapdqzob/due_8735.jpeg"),
        ]);

        await CreateSubpageAsync(repository, rcv, "Escaperummet",
        [
            new("Operation Genbrug", "Et escape room, hvor I løser gåder med ting, tal og fakta om genbrug."),
            new("Godt at vide", "Gratis. Ca. 30 minutter, og I har 20 minutter til at løse gåden. For familier, skoleklasser og SFO. Book en tid på vejle.dk."),
        ],
        [
            new("Operation Genbrug (foto: Vejle Kommune)", "https://www.vejle.dk/media/1awfzral/hero-til-hjemmeside.jpg"),
        ]);

        await CreateSubpageAsync(repository, rcv, "Genbrugsbutikken",
        [
            new("Gratis genbrugsguld", "Butikken er fyldt med ting, der kan bruges igen: bestik, porcelæn, møbler, cykler og legetøj. Alt er gratis."),
            new("Godt at vide", "Åbent hverdage 7-17.30 og weekend 9-17.30. Lukket 24., 25. og 31. december og 1. januar. Drives sammen med JOBVejle."),
        ],
        [
            new("Butikken på RCV (foto: Vejle Kommune)", "https://www.vejle.dk/media/2gvlcqbb/butikken.jpg"),
        ]);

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

        app.Logger.LogInformation("Demo-data oprettet: 7 faktasider");
    }

    // Faktasiden bygges af domænet (samme regler som API'et), kobles til udstillingen og får en fakta-knap
    private static FactPage Create(string title, Guid exhibitionId, int slot, string buttonText,
        IReadOnlyList<NewFactBox> factBoxes, IReadOnlyList<NewMediaBox> mediaBoxes)
    {
        var page = FactPage.Create(title, factBoxes, mediaBoxes);
        page.LinkToExhibition(exhibitionId);
        page.SetExhibitionButton(exhibitionId, slot, buttonText);
        page.Publish(); // Demo-data vises på skærmene med det samme
        return page;
    }

    // Et tilbud under "Mød Otto på RCV". Gæsten vælger det fra forsiden, så det får ingen knap på startsiden
    private static async Task CreateSubpageAsync(IFactPageRepository repository, FactPage parent, string title,
        IReadOnlyList<NewFactBox> factBoxes, IReadOnlyList<NewMediaBox> mediaBoxes)
    {
        var page = FactPage.Create(title, factBoxes, mediaBoxes);
        page.SetParent(parent, hasSubpages: false);
        page.Publish();
        await repository.CreateAsync(page);
    }
}
