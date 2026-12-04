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
            Q("Hvor skal en tom mælkekarton hen?", ["Pap", "Mad- og drikkekartoner", "Restaffald"], 1,
                "Vidste du, at kartoner skal tømmes, før de bliver smidt ud? Rester af mælk lugter hurtigt."),
            Q("Hvor skal et brugt batteri hen?", ["Restaffald", "Metal", "Farligt affald"], 2,
                "Vidste du, at genopladelige batterier kan bruges hundredvis af gange? Det sparer både penge og ressourcer."),
            Q("En pizzabakke med fedt og madrester skal i …", ["Restaffald", "Pap", "Madaffald"], 0,
                "Vidste du, at en ren pizzabakke kan bruges igen, fx som underlag, når du maler eller bygger noget?"),
            Q("Hvor skal kaffegrums og teposer hen?", ["Papir", "Madaffald", "Restaffald"], 1,
                "Vidste du, at kaffebønner faktisk er kerner fra et rødt bær?"),
            Q("Hvad kan knust glas blive til?", ["Nyt glas – igen og igen", "Kun vejfyld", "Ingenting"], 0,
                "Vidste du, at glas laves af sand, soda og kalk, som smeltes ved meget høj temperatur?"),
            Q("Hvad betyder pantmærket på en dåse?", ["Den er lavet af genbrug", "Den skal i metal",
                "Du får penge tilbage, når du afleverer den"], 2,
                "Vidste du, at Danmark har haft pant på flasker i mere end 100 år?"),
            Q("Hvor skal en tom shampooflaske hen?", ["Plast", "Restaffald", "Farligt affald"], 0,
                "Vidste du, at mange flasker har et lille symbol i bunden, der viser, hvad de er lavet af?"),
            Q("Hvor skal et par hullede bukser hen, som ingen kan bruge?", ["Restaffald", "Tekstilaffald", "Pap"], 1,
                "Vidste du, at det kræver flere tusind liter vand at lave et enkelt par jeans?"),
            Q("Hvor skal en tom konservesdåse hen?", ["Glas", "Restaffald", "Metal"], 2,
                "Vidste du, at konservesdåsen blev opfundet for over 200 år siden, så soldater og søfolk kunne have mad med på lange rejser?"),
            Q("Hvorfor er det vigtigt at sortere affald?", ["Så skraldespanden bliver tungere", "Det er ligegyldigt",
                "Så det kan blive til nye ting"], 2,
                "Vidste du, at hver dansker i gennemsnit smider flere hundrede kilo husholdningsaffald ud om året?"),
        ]));

        await repository.AddAsync(CreateQuiz(DemoIds.ClimateQuiz, "Klimaquiz", DemoIds.EverydayClimate,
        [
            Q("Hvilken mad giver mest CO₂ pr. kilo?", ["Bønner", "Oksekød", "Kylling"], 1,
                "Vidste du, at den mad, vi spiser, står for en stor del af en families klimaaftryk?"),
            Q("Hvad sparer mest energi, når du vasker tøj?", ["Ekstra skyllemiddel", "Halvfulde maskiner",
                "Lavere temperatur"], 2,
                "Vidste du, at tøj holder længere, når det ikke bliver vasket for tit? Meget tøj kan bare luftes."),
            Q("Hvad er bedst for klimaet på en kort tur til skole?", ["Cykle eller gå", "Blive kørt i bil", "Tage en taxa"], 0,
                "Vidste du, at transport står for en stor del af Danmarks udledning af CO₂?"),
            Q("Hvad sker der, når du slukker for standby på tv'et?", ["Tv'et går i stykker", "Du sparer strøm", "Ingenting"], 1,
                "Vidste du, at mere og mere af Danmarks strøm kommer fra vindmøller?"),
            Q("Hvorfor er det godt for klimaet at købe brugt tøj?", ["Der skal ikke laves nyt tøj",
                "Det er altid pænere", "Det holder længere"], 0,
                "Vidste du, at RessourceCenter Vejle har sin egen genbrugsbutik, hvor brugte ting får et nyt liv?"),
            Q("Hvilken pære bruger mindst strøm?", ["Gammeldags glødepære", "LED-pære", "Halogenpære"], 1,
                "Vidste du, at glødepæren blev opfundet for over 140 år siden?"),
            Q("Hvad er bedst at gøre med mad, der er tilovers?", ["Smide den ud", "Spise den i morgen eller fryse den",
                "Lade den stå på bordet"], 1,
                "Vidste du, at danskerne tilsammen smider flere hundrede tusind ton mad ud hvert år?"),
            Q("Hvad er CO₂?", ["En gas, der varmer kloden op, når der er for meget af den", "En slags plastik",
                "Et dyr i havet"], 0,
                "Vidste du, at træer er nogle af naturens bedste hjælpere i kampen mod klimaforandringer?"),
        ]));

        await repository.AddAsync(CreateQuiz(DemoIds.WaterQuiz, "Vandquiz", DemoIds.WaterCycle,
        [
            Q("Hvor kommer det meste drikkevand i Danmark fra?", ["Havvand", "Grundvand", "Regnvand fra tagrender"], 1,
                "Vidste du, at dansk drikkevand bliver kontrolleret jævnligt, så det er sikkert at drikke fra hanen?"),
            Q("Hvor meget vand bruger en dansker ca. om dagen derhjemme?", ["Ca. 10 liter", "Ca. 100 liter", "Ca. 1.000 liter"], 1,
                "Vidste du, at det kræver energi at varme det varme vand op, der kommer ud af hanen?"),
            Q("Hvad kan du gøre for at spare vand?", ["Lade vandet løbe, mens du børster tænder", "Tage kortere bade",
                "Skylle opvasken under rindende vand"], 1,
                "Vidste du, at en dryppende vandhane kan spilde mange liter vand i løbet af et døgn?"),
            Q("Hvad sker der med spildevandet fra dit toilet?", ["Det renses på et renseanlæg",
                "Det løber direkte ud i havet", "Det bliver til drikkevand med det samme"], 0,
                "Vidste du, at kun toiletpapir og det, der kommer fra kroppen, må skylles ud i toilettet?"),
            Q("Hvorfor må man ikke hælde stegefedt i vasken?", ["Det kan stoppe kloakken", "Det gør vandet sødt",
                "Det må man godt"], 0,
                "Vidste du, at brugt madolie kan laves om til biobrændstof?"),
            Q("Hvad er grundvand?", ["Vand fra havet", "Vand i svømmehaller", "Regnvand, der er sivet ned i jorden"], 2,
                "Vidste du, at noget grundvand er flere tusind år gammelt?"),
            Q("Hvor meget af Jordens overflade er dækket af vand?", ["Ca. 10 %", "Ca. 70 %", "Ca. 40 %"], 1,
                "Vidste du, at kun en meget lille del af alt vandet på Jorden er ferskvand, vi kan drikke?"),
            Q("Hvad kan du bruge regnvand til i haven?", ["Vande blomster og grøntsager", "Drikkevand uden at rense det",
                "Ingenting"], 0,
                "Vidste du, at Danmark får mest regn om efteråret?"),
        ]));

        app.Logger.LogInformation("Demo-data oprettet: 3 quizzer");
    }

    private static NewQuestion Q(string text, string[] answers, int correctIndex, string explanation) =>
        new(text, answers, correctIndex, explanation);

    // Quizzen bygges af domænet (samme regler som API'et), men med et fast id, så Core's demo-highscores passer til den.
    // Id'et sættes, før spørgsmålene tilføjes, fordi spørgsmålene gemmer quizzens id
    private static Quiz CreateQuiz(Guid id, string title, Guid exhibitionId, IReadOnlyList<NewQuestion> questions)
    {
        var quiz = (Quiz)Activator.CreateInstance(typeof(Quiz), BindingFlags.NonPublic | BindingFlags.Instance, null, [title], null)!;
        typeof(Quiz).GetProperty(nameof(Quiz.Id))!.SetValue(quiz, id);

        foreach (var question in questions)
            quiz.AddQuestion(question);

        quiz.LinkToExhibition(exhibitionId);
        quiz.Publish(); // Demo-data vises på skærmene med det samme
        return quiz;
    }
}
