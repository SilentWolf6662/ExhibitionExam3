using Exhibition.Web.Services;

namespace Exhibition.Web;

// Én replik i Ottos historie. Er Answers sat, er replikken et gættespørgsmål
public record OttoLine(string Text, string Emoji, OttoPose Pose, bool Mirrored = false,
                       string[]? Answers = null, int CorrectAnswer = 0, string? Explanation = null)
{
    public bool IsQuestion => Answers is { Length: > 0 };
}

// En ting, som Otto kan fortælle historien om, på siden "Hvad sker der med...?" (MaterialJourneyPage)
public record MaterialJourney(string Name, string Emoji, IReadOnlyList<OttoLine> Lines);

// Standard-historierne. Vises, når intet er udgivet under /admin/faste-sider/hvad-sker-der-med,
// eller hvis indholdet ikke kan hentes. Admin kan også starte forfra med dem ("Nulstil til standard")
public static class MaterialJourneys
{
    public static readonly IReadOnlyList<MaterialJourney> Defaults =
[
    // ---------- Aluminium ----------
    new("Dåsen", "🥫",
        [
            new("Hej! Det her er min ven Dåsen. Skal vi se, hvad der sker, når den bliver smidt ud?",
                "🥫", OttoPose.Waving),
            new("Først bliver Dåsen hentet af skraldebilen og kørt hen til et sorteringsanlæg.",
                "🚛", OttoPose.Standing),
            new("Hvad tror du, der finder aluminium blandt alt det andet affald?",
                "❓", OttoPose.Standing,
                Answers: ["🧲 En magnet", "🤖 En robot"], CorrectAnswer: 0,
                Explanation: "En særlig magnet skubber aluminium væk fra resten af affaldet."),
            new("Så bliver Dåsen vasket og klippet i små stykker.",
                "✂️", OttoPose.Standing, Mirrored: true),
            new("Bagefter bliver stykkerne smeltet ved over 600 grader. Puha, varmt!",
                "🔥", OttoPose.Waving, Mirrored: true),
            new("Og vupti! Nu er Dåsen blevet til en helt ny dåse. Aluminium kan genanvendes igen og igen!",
                "✨", OttoPose.Waving),
        ]),

        // ---------- Glas ----------
        new("Flasken", "🍾",
        [
            new("Se, her er Flasken! Den er lavet af glas. Lad os følge den på dens rejse.",
                "🍾", OttoPose.Waving),
            new("Når du putter Flasken i glascontaineren, bliver den kørt hen til et glasværk.",
                "🚛", OttoPose.Standing),
            new("På glasværket bliver glasset sorteret efter farve. Hvorfor tror du, man gør det?",
                "❓", OttoPose.Standing,
                Answers: ["🎨 Fordi det ser pænt ud", "🍾 Så nye flasker får den rigtige farve"], CorrectAnswer: 1,
                Explanation: "Klart glas skal blive til klart glas igen, og grønt glas til grønt."),
            new("Så bliver glasset knust til små stykker, som hedder skår.",
                "🔨", OttoPose.Standing, Mirrored: true),
            new("Skårene bliver smeltet i en kæmpe ovn, der er meget varmere end din ovn derhjemme.",
                "🔥", OttoPose.Standing, Mirrored: true),
            new("Og nu er Flasken blevet til en ny flaske! Glas kan smeltes om igen og igen uden at blive dårligere.",
                "✨", OttoPose.Waving),
        ]),

        // ---------- Papir ----------
        new("Avisen", "📰",
        [
            new("Hej Avisen! Når vi har læst den, kan den blive til nyt papir. Skal vi se hvordan?",
                "📰", OttoPose.Waving),
            new("Avisen bliver samlet ind og kørt til en papirfabrik.",
                "🚛", OttoPose.Standing),
            new("Her bliver papiret blandet med vand, så det bliver til en grød, der hedder papirmasse.",
                "💧", OttoPose.Standing, Mirrored: true),
            new("Blækket bliver vasket ud, og massen bliver presset og tørret til nyt papir.",
                "🧻", OttoPose.Standing),
            new("Hvor mange gange tror du, papir kan genanvendes?",
                "❓", OttoPose.Standing,
                Answers: ["♾️ Uendeligt mange gange", "🔢 Omkring 5 til 7 gange"], CorrectAnswer: 1,
                Explanation: "Papirets små fibre bliver kortere hver gang, så til sidst kan de ikke holde sammen længere."),
            new("Så Avisen kan blive til nyt papir flere gange. Det sparer en masse træer!",
                "🌳", OttoPose.Waving, Mirrored: true),
        ]),

        // ---------- Pap ----------
        new("Papkassen", "📦",
        [
            new("Her er Papkassen. Den kom med posten, og nu er den tom. Hvad sker der så?",
                "📦", OttoPose.Waving),
            new("Hvordan skal pap helst være, når du smider det ud?",
                "❓", OttoPose.Standing,
                Answers: ["✅ Rent og tørt", "🍕 Vådt og fedtet"], CorrectAnswer: 0,
                Explanation: "Fedt og vand ødelægger papfibrene. En fedtet pizzabakke hører til restaffald."),
            new("Papkassen bliver foldet sammen og kørt væk sammen med en masse andet pap.",
                "🚛", OttoPose.Standing, Mirrored: true),
            new("Pappet bliver presset sammen til store firkantede klodser, som hedder baller.",
                "🧱", OttoPose.Standing, Mirrored: true),
            new("På fabrikken bliver ballerne opløst i vand og lavet til nyt pap.",
                "💧", OttoPose.Standing),
            new("Og vupti! Papkassen er blevet til en ny papkasse, klar til nye pakker!",
                "✨", OttoPose.Waving),
        ]),

        // ---------- Plast ----------
        new("Shampooflasken", "🧴",
        [
            new("Hej Shampooflasken! Den er lavet af plast. Lad os se, hvad der sker med den.",
                "🧴", OttoPose.Waving),
            new("Flasken bliver hentet og kørt til et sorteringsanlæg for plast.",
                "🚛", OttoPose.Standing),
            new("Der findes mange slags plast. Hvorfor tror du, de skal sorteres hver for sig?",
                "❓", OttoPose.Standing,
                Answers: ["🔢 For at tælle dem", "🌡️ Fordi de smelter forskelligt"], CorrectAnswer: 1,
                Explanation: "Hver plasttype skal behandles på sin egen måde for at blive til god ny plast."),
            new("Så bliver plasten vasket og skåret i små flager.",
                "🫧", OttoPose.Standing, Mirrored: true),
            new("Flagerne bliver smeltet og lavet til små plastkorn, som fabrikker kan bruge igen.",
                "⚪", OttoPose.Standing, Mirrored: true),
            new("Plastkornene kan blive til nye flasker, bakker eller spande. Godt klaret, Shampooflasken!",
                "✨", OttoPose.Waving),
        ]),

        // ---------- Metal ----------
        new("Pande", "🍳",
        [
            new("Her er Panden. Den er blevet gammel og bulet. Men den er lavet af jern, og det er smart!",
                "🍳", OttoPose.Waving),
            new("Panden bliver afleveret på genbrugspladsen i containeren til metal.",
                "🏭", OttoPose.Standing),
            new("Store magneter samler jern og stål op fra resten af metallet.",
                "🧲", OttoPose.Standing, Mirrored: true),
            new("Så bliver metallet smeltet i en ovn, der er så varm, at jern bliver flydende.",
                "🔥", OttoPose.Standing),
            new("Hvad tror du, en gammel pande kan blive til?",
                "❓", OttoPose.Standing,
                Answers: ["🚲 En del af en ny cykel", "🍞 Et brød"], CorrectAnswer: 0,
                Explanation: "Det nye stål kan blive til næsten alt, fx cykler, biler eller nye gryder."),
            new("Metal kan genanvendes igen og igen. Panden får et helt nyt liv!",
                "✨", OttoPose.Waving, Mirrored: true),
        ]),

        // ---------- Madaffald ----------
        new("Bananskrællen", "🍌",
        [
            new("Hej Bananskrællen! Den kan vi ikke spise, men den kan stadig gøre gavn. Kom med!",
                "🍌", OttoPose.Waving),
            new("Bananskrællen kommer i skraldespanden til madaffald og bliver kørt til et biogasanlæg.",
                "🚛", OttoPose.Standing),
            new("Hvem tror du, der spiser madaffaldet på biogasanlægget?",
                "❓", OttoPose.Standing,
                Answers: ["🐷 Grise", "🦠 Bittesmå bakterier"], CorrectAnswer: 1,
                Explanation: "Milliarder af små bakterier spiser madaffaldet og laver en gas, der hedder biogas."),
            new("Biogassen bliver brugt til at lave varme og strøm til vores huse.",
                "⚡", OttoPose.Standing, Mirrored: true),
            new("Det, der er tilbage, bliver til gødning, som landmanden kommer på sine marker.",
                "🌾", OttoPose.Standing, Mirrored: true),
            new("Så Bananskrællen hjælper både med at varme husene og få nye planter til at gro!",
                "✨", OttoPose.Waving),
        ]),

        // ---------- Tekstiler ----------
        new("T-shirten", "👕",
        [
            new("Her er T-shirten! Den er blevet for lille. Men den skal ikke i skraldespanden!",
                "👕", OttoPose.Waving),
            new("T-shirten bliver afleveret i en container til tøj og bliver kørt hen for at blive sorteret.",
                "🚛", OttoPose.Standing),
            new("Hvad tror du, der sker med en T-shirt, der stadig er hel og pæn?",
                "❓", OttoPose.Standing,
                Answers: ["🏪 Den bliver solgt i en genbrugsbutik", "🔥 Den bliver brændt"], CorrectAnswer: 0,
                Explanation: "Hele og pæne ting kan bruges af en anden, og det er det allerbedste for miljøet."),
            new("Tøj, der er slidt i stykker, kan blive klippet til klude.",
                "🧽", OttoPose.Standing, Mirrored: true),
            new("Eller det kan blive revet op til tråde, så der kan laves nyt stof.",
                "🧶", OttoPose.Standing, Mirrored: true),
            new("Så T-shirten kan få et nyt liv, enten hos en ny ejer eller som noget helt nyt!",
                "✨", OttoPose.Waving),
        ]),

        // ---------- Elektronik ----------
        new("Mobilen", "📱",
        [
            new("Se, Mobilen! Den virker ikke længere. Men den er fyldt med noget værdifuldt.",
                "📱", OttoPose.Waving),
            new("Gammel elektronik må ikke i skraldespanden. Den skal afleveres på genbrugspladsen.",
                "🏭", OttoPose.Standing),
            new("Hvad tror du, der gemmer sig inde i en gammel mobil?",
                "❓", OttoPose.Standing,
                Answers: ["🍫 Chokolade", "🪙 Små mængder guld"], CorrectAnswer: 1,
                Explanation: "Inde i mobiler er der metaller som kobber, sølv og en lille smule guld."),
            new("Først bliver batteriet og andre farlige dele taget forsigtigt ud.",
                "🔋", OttoPose.Standing, Mirrored: true),
            new("Så bliver resten skilt ad, og metallerne bliver hentet ud, så de kan bruges igen.",
                "🔧", OttoPose.Standing, Mirrored: true),
            new("Metallerne fra Mobilen kan blive til en helt ny mobil. Smart, ikke?",
                "✨", OttoPose.Waving),
        ]),
    ];
}