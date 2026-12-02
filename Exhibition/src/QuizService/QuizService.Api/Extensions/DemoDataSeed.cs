using System.Reflection;
using Exhibition.ContractsLib.Demo;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Queries.Interfaces;

namespace QuizService.Api.Extensions;

/// <summary>
/// Opretter demo-quizzer, når der ingen quizzer er (tom database), så alle i gruppen har de samme, meningsfulde data.
/// Rører aldrig eksisterende data. Slås fra med "Seed:DemoData": false.
/// Quizzerne kobles til demo-udstillingerne fra Core (samme DemoIds)
/// </summary>
public static class DemoDataSeed
{
    public static async Task SeedDemoDataAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Seed:DemoData", true))
            return;

        using var scope = app.Services.CreateScope();
        var queries = scope.ServiceProvider.GetRequiredService<IQuizQueries>();

        if ((await queries.GetAllAsync()).Count > 0)
            return;

        var repository = scope.ServiceProvider.GetRequiredService<IQuizRepository>();

        await repository.AddAsync(CreateQuiz(DemoIds.SortingQuiz, "Sorteringsquiz", DemoIds.WasteJourney,
        [
            Q("Hvor skal en tom mælkekarton hen?", ["Pap", "Mad- og drikkekartoner", "Restaffald"], 1),
            Q("Hvor skal et brugt batteri hen?", ["Restaffald", "Metal", "Farligt affald"], 2),
            Q("En pizzabakke med fedt og madrester skal i …", ["Restaffald", "Pap", "Madaffald"], 0),
            Q("Hvor skal kaffegrums og teposer hen?", ["Papir", "Madaffald", "Restaffald"], 1),
            Q("Hvad kan knust glas blive til?", ["Nyt glas – igen og igen", "Kun vejfyld", "Ingenting"], 0),
            Q("Hvad betyder pantmærket på en dåse?", ["Den er lavet af genbrug", "Den skal i metal",
                "Du får penge tilbage, når du afleverer den"], 2),
            Q("Hvor skal en tom shampooflaske hen?", ["Plast", "Restaffald", "Farligt affald"], 0),
            Q("Hvor skal et par hullede bukser hen, som ingen kan bruge?", ["Restaffald", "Tekstilaffald", "Pap"], 1),
            Q("Hvor skal en tom konservesdåse hen?", ["Glas", "Restaffald", "Metal"], 2),
            Q("Hvorfor er det vigtigt at sortere affald?", ["Så skraldespanden bliver tungere", "Det er ligegyldigt",
                "Så det kan blive til nye ting"], 2),
        ]));

        await repository.AddAsync(CreateQuiz(DemoIds.ClimateQuiz, "Klimaquiz", DemoIds.EverydayClimate,
        [
            Q("Hvilken mad giver mest CO₂ pr. kilo?", ["Bønner", "Oksekød", "Kylling"], 1),
            Q("Hvad sparer mest energi, når du vasker tøj?", ["Ekstra skyllemiddel", "Halvfulde maskiner",
                "Lavere temperatur"], 2),
            Q("Hvad er bedst for klimaet på en kort tur til skole?", ["Cykle eller gå", "Blive kørt i bil", "Tage en taxa"], 0),
            Q("Hvad sker der, når du slukker for standby på tv'et?", ["Tv'et går i stykker", "Du sparer strøm", "Ingenting"], 1),
            Q("Hvorfor er det godt for klimaet at købe brugt tøj?", ["Der skal ikke laves nyt tøj",
                "Det er altid pænere", "Det holder længere"], 0),
            Q("Hvilken pære bruger mindst strøm?", ["Gammeldags glødepære", "LED-pære", "Halogenpære"], 1),
            Q("Hvad er bedst at gøre med mad, der er tilovers?", ["Smide den ud", "Spise den i morgen eller fryse den",
                "Lade den stå på bordet"], 1),
            Q("Hvad er CO₂?", ["En gas, der varmer kloden op, når der er for meget af den", "En slags plastik",
                "Et dyr i havet"], 0),
        ]));

        await repository.AddAsync(CreateQuiz(DemoIds.WaterQuiz, "Vandquiz", DemoIds.WaterCycle,
        [
            Q("Hvor kommer det meste drikkevand i Danmark fra?", ["Havvand", "Grundvand", "Regnvand fra tagrender"], 1),
            Q("Hvor meget vand bruger en dansker ca. om dagen derhjemme?", ["Ca. 10 liter", "Ca. 100 liter", "Ca. 1.000 liter"], 1),
            Q("Hvad kan du gøre for at spare vand?", ["Lade vandet løbe, mens du børster tænder", "Tage kortere bade",
                "Skylle opvasken under rindende vand"], 1),
            Q("Hvad sker der med spildevandet fra dit toilet?", ["Det renses på et renseanlæg",
                "Det løber direkte ud i havet", "Det bliver til drikkevand med det samme"], 0),
            Q("Hvorfor må man ikke hælde stegefedt i vasken?", ["Det kan stoppe kloakken", "Det gør vandet sødt",
                "Det må man godt"], 0),
            Q("Hvad er grundvand?", ["Vand fra havet", "Vand i svømmehaller", "Regnvand, der er sivet ned i jorden"], 2),
            Q("Hvor meget af Jordens overflade er dækket af vand?", ["Ca. 10 %", "Ca. 70 %", "Ca. 40 %"], 1),
            Q("Hvad kan du bruge regnvand til i haven?", ["Vande blomster og grøntsager", "Drikkevand uden at rense det",
                "Ingenting"], 0),
        ]));

        app.Logger.LogInformation("Demo-data oprettet: 3 quizzer");
    }

    private static NewQuestion Q(string text, string[] answers, int correctIndex) => new(text, answers, correctIndex);

    // Quizzen bygges af domænet (samme regler som API'et), men med et fast id, så Core's demo-highscores passer til den.
    // Id'et sættes, før spørgsmålene tilføjes, fordi spørgsmålene gemmer quizzens id
    private static Quiz CreateQuiz(Guid id, string title, Guid exhibitionId, IReadOnlyList<NewQuestion> questions)
    {
        var quiz = (Quiz)Activator.CreateInstance(typeof(Quiz), BindingFlags.NonPublic | BindingFlags.Instance, null, [title], null)!;
        typeof(Quiz).GetProperty(nameof(Quiz.Id))!.SetValue(quiz, id);

        foreach (var question in questions)
            quiz.AddQuestion(question);

        quiz.LinkToExhibition(exhibitionId);
        return quiz;
    }
}
