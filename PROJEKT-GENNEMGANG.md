# Gennemgang af projektet – 2. december 2026 (opdateret)

Gennemgang af projektet sammenholdt med eksamensopgaven og Økolariets ønsker (Kirstines mail).
Løsningen bygger uden fejl og advarsler. Testene: **alle 213 består**. Alle services har nu tests (FactService fik sit testprojekt i dag). Alle tre services virker nu både med Redis (standard) og MySQL.

**Prioritet:** 🔴 Høj · 🟡 Mellem · 🟢 Lav

## Åbne punkter

| # | Område | Hvad | Type | Prioritet | Hvor |
|---|---|---|---|---|---|
| 2 | PO-ønske | Ingen sammenligning med **alle** gæster (fx gennemsnit eller "du klarede dig bedre end X % af gæsterne"). Highscore viser kun top 10 | Mangler | 🔴 | `HighscoreController` + web |
| 6 | Sider | Standard-siderne "Mød mig" (`/moed-otto`) og "Hvad sker der med...?" er pladsholdere. De vises, når fakta-knappen ikke har en faktaside i admin | Mangler | 🟢 | `MeetOttoPage`, `MaterialJourneyPage` |
| 23 | Docker | Tjek efter næste push med GitHub Actions, at FactService-imaget hedder `fact-api` på ghcr.io (som i `docker-compose.yml`). Lokalt virker `docker compose up -d --build` uanset | Tjek | 🟢 | `docker-compose.yml` |

## Rettet

| # | Hvad var problemet | Rettelse |
|---|---|---|
| 7 | Web-appen kunne ikke nå API'et i Docker | Ny `wwwroot/appsettings.Production.json` peger på gatewayen (`http://localhost:8080`). Under udvikling bruges stadig `7124` |
| 8 | Gatewayens CORS blokerede web-appen i Docker | `http://localhost:8081` er tilføjet i `CorsDI.cs` |
| 9 | FactService manglede i `docker-compose.yml` | `fact-api` + Dapr-sidecar tilføjet (Redis som de andre), og gatewayen kender adressen |
| 10 | FactBox-ruten `~/api/FactPage/...` kunne ikke nås gennem gatewayen | Rettet til `~/api/fact-page/{id}/fact-box` |
| 11 | `GET /api/question` viste det rigtige svar uden login | `[Authorize]` på `GET api/question` og `GET api/question/{id}`. Gæster bruger `api/quiz/{id}/question`, der ikke sender det rigtige svar |
| 12 | `HighscoreTest` fejlede (forventede `33.3`) | Testen følger nu koden: hele procent (`33`), og der er tilføjet et `2/3 → 67`-tilfælde |
| 14 | Otto sagde en gammel besked på highscore-siden | Otto siger "Et øjeblik…" og derefter fx "Du fik 75 %. Se hvordan du klarede dig mod de andre!" |
| 15 | Gæsten kunne ikke se sin score uden for top 10 | Egen score vises under listen ("⋯" og "Dig"). `Highscoreboard` har fået parameteren `OwnScore` i stedet for `HighlightPlayerNumber` |
| 16 | Procent var `double` i Core og `int` i web | `HighscoreDto.ScorePercentage` er nu `int` |
| 17 | Highscoren kunne komme for sent (eventual consistency) | Highscore-siden prøver op til 4 gange med 0,5 sekunders mellemrum. Kan stadig nævnes i rapporten |
| 18 | Engelsk tekst på siderne | "Indlæser...", "Affaldshierarki", "Siden findes ikke", `<title>Økolariet</title>`, `lang="da"`. Fanen viser udstillingens/quizzens navn |
| 19 | Forskellige knaptekster | Ens overalt: "Prøv igen" og "Tilbage til startsiden" |
| 20 | Ubrugt kode | Slettet: `OttoOdderComponent`, `NavMenu`, `weather.json`, `ToExhibition()`, den "MIDLERTIDIG" blob-kode og `Enums/dummy.cs`. `dummy.cs` i de tomme testprojekter er beholdt til #13 |
| 21 | Ugyldig HTML på udstillingssiderne | `<header>`/`<body>` og den løse `)` er fjernet. "List af" er rettet til "Liste over" |
| 24 | Admin-sider | `/admin` med login (JWT), udstillinger (opret/ret/slet), quizzer (opret med spørgsmål, ret titel, vis på udstillinger), spørgsmål og svar (opret/ret/slet, vælg rigtigt svar), nulstil highscore, opret administrator og vælg hvilken udstilling skærmen viser (gemmes i skærmens browser, ellers bruges `Kiosk:ExhibitionId`). Nyt endpoint `GET api/quiz/{id}/question/admin` (kræver login) giver spørgsmål med det rigtige svar |
| 25 | Faktabokse i Redis manglede `FactPageId`, så `GET api/fact-page/{id}/fact-box` gav en tom liste, og sletning af en faktaboks gav 404 | `RedisFactBoxRepositoryImpl` gemmer og læser nu `FactPageId`. Admin har fået "Fakta" (`/admin/fakta`): opret/ret/slet faktasider og faktabokse og vis siden på udstillinger. Faktabokse gemt før rettelsen mangler feltet og skal oprettes igen |
| 26 | Startsidens to fakta-knapper kunne ikke styres | Under `/admin/fakta` vælges pr. udstilling, hvilken fakta-knap (1 eller 2) der åbner faktasiden, og knappens tekst. Gemmes på koblingen faktaside-udstilling i FactService (`PUT api/fact-page/{id}/exhibition/{id}/button`). Uden valg vises standard-knapperne (Mød Otto på RCV, Hvad sker der med...?). Faktasiden vises på `/fakta/{titel}`. EF-modellen har fået `ButtonSlot`/`ButtonText`, så en migration skal med, når FactService får migrationer |
| 27 | Admin-siderne var svære at overskue (brugervenligheds-gennemgang) | Hver udstilling har sin egen side med en **Startside-oversigt** over de 4 knapper og hvad de åbner (`StartPage` bruges af både admin og skærm). Advarsel ved ændringer, der ikke er gemt, "Ikke gemt"-mærker, login overlever F5 (sessionStorage), "Se som gæst" skifter ikke skærmen (`?preview=true`), sletning af en udstilling kobler quizzer og faktasider fra, og administratorer kan ses, få ny adgangskode og slettes (ikke sig selv eller den sidste) |
| 28 | Anden brugervenligheds-gennemgang af admin | Udløbet login viser login ovenpå siden (intet tabes) og advarer 5 min før. Knapperne hedder ens overalt (Quiz-knap, Fast knap, Fakta-knap 1/2). Quiz og faktasider vælges direkte på knappen ("Skift") på udstillingens side. Kun rigtige ændringer giver "ikke gemt"-advarsel. Skærmindstillingen er flyttet nederst. "Se som gæst" på en quiz kommer ikke på highscoren (`Player.IsPreview`, ingen `quiz-completed`). Faktasider oprettes på egen side med flere faktabokse. Advarsel ved ny quiz på en udstilling, der allerede har en |
| 29 | Merge af medieboksene (FactService) | Konflikter løst, så både fakta-knapper og mediebokse virker. Rettet i det flettede: `FactBox.Update` brugte de gamle værdier, mediebokse manglede `FactPageId` i Redis, sletning af medieboks kaldte `RemoveFactBox`, og ruten `~/api/FactPage/...` kunne ikke nås gennem gatewayen |
| 30 | Mediebokse manglede i web | Admin: "Billeder og videoer" på faktasiden og ved oprettelse. Billede fra computeren (gøres automatisk mindre) eller link (billede, video, YouTube), med forhåndsvisning. Gæster ser tekstbokse og billeder/videoer på `/fakta/{titel}`. Uploadede billeder gemmes som tekst i databasen (ingen fil-lagring endnu) |
| 31 | "Tilbage til admin" | "Se som gæst" viser en bar på gæstesiderne med vej tilbage til den admin-side, man kom fra (`AdminPreview`) |
| 32 | MySQL virkede kun for Core | QuizService og FactService har fået migrationer (`InitialCreate`, egne historik-tabeller i den fælles database) og kører dem ved opstart. Core manglede tabellen `Highscores` (ny migration `AddHighscores`). EF-fejl rettet: `MediaBoxConfiguration` blev ikke brugt, og nøgler i ejede lister (svar, udstillingskoblinger) blev gemt som UPDATE i stedet for INSERT. Hele flowet er testet mod MySQL |
| 33 | Siden `/fact-page` ("Mød mig") kunne ikke nås | Teksten er flyttet til `/moed-otto`, som startsiden peger på. `/fact-page` og pladsholderne `FactBox`/`SubFactBox` er fjernet |
| 34 | Gamle faktabokse/mediebokse i Redis uden `FactPageId` | Findes via faktasidens liste, vises og kan rettes/slettes. Feltet skrives tilbage første gang (`RedisFactPageLookup`) |
| 35 | Kiosken var svær at komme væk fra og nem at komme til at zoome/markere på | Grøn bar øverst på alle gæstesider med en stor "Startskærm"-knap til venstre (skjult på startskærmen) og "Økolariet" i midten. Knapper på andre sider hedder nu "Tilbage til startskærmen". "Se som gæst" fra admin viser "Tilbage til admin" i samme bar. Ingen tekstmarkering, kontekstmenu, zoom eller "træk ned for at genindlæse" på gæstesiderne (admin er uændret). Større tekst på resultatsiden. `MinLoadingMilliseconds` er 0 i drift og kun 1500 under udvikling (`wwwroot/appsettings.Development.json`) |
| 36 | Baren viste altid "Økolariet", og sidetitlerne var tynde | Baren viser udstillingens titel ("Økolariet" mens den hentes). Sidetitler er kraftige og grønne, så de passer til resten af kiosken. "Startskærm" står med små bogstaver |
| 37 | Ingen fælles testdata | Hver service opretter demo-data ved opstart, hvis dens database er tom (Redis og MySQL): 3 udstillinger (Affaldets rejse, Klima i hverdagen, Vandets kredsløb), 3 quizzer (10, 8 og 8 spørgsmål) og 3 faktasider med fakta-knapper og billeder. Highscore-listerne starter tomme. Faste id'er i `DemoIds` (ContractsLib), og den første udstilling er skærmens standard (`Kiosk:ExhibitionId`). Slås fra med `Seed:DemoData: false` |
| 38 | Kiosken så generisk ud ("AI-agtig") | Varm papir-baggrund, overskrifter i serif, rolige kort, naturfarver på svarknapperne, Radzens knapper uden STORE BOGSTAVER og pink. Highscore-panelet og blobsene beholder deres oprindelige udseende |
| 39 | Quizzen | Bogstaver A/B/C på svarene, det valgte svar bliver grønt/rødt et øjeblik, fremdriftslinje der når 100 %, procent på resultatet ("7 ud af 10 rigtige (70 %)") og ingen "Færdig!" |
| 40 | Farvetema pr. udstilling | Vælges i admin (6 faste temaer). Gemmes på udstillingen i Core (ny migration) og farver bar, titler og Radzens knapper |
| 41 | Sikkerhed og drift | Højst 10 login-forsøg pr. minut. JWT-nøglen kan ligge i user secrets. Spillere i Redis slettes efter et døgn. README tilføjet. CI accepterer ikke længere testprojekter uden tests |
| 42 | Oprydning | Udkommenteret kode, ubrugt `AnswerOptionService`, gamle udkommenterede tests og en tom `dapr`-mappe er fjernet. Nullable-advarsler i FactService rettet. Rullebjælker på faktasiderne fjernet |

## Forslag til fordeling

- **Større opgaver:** #2 sammenligning med alle gæster, integrationstests mod Redis/MySQL
- **Mindre:** #6 de to pladsholdersider
- **Før fremvisning:** #23

## Det der virker

- Quiz med spørgsmål pr. quiz, svar bedømmes i QuizService (det rigtige svar sendes ikke til browseren)
- Highscore-side med podie, top 10, procent og fremhævning af gæstens egen score (også uden for top 10)
- Otto som guide i venstre side, der reagerer på rigtige og forkerte svar og skifter blødt mellem stillinger
- Startside med fire blobs, "Er du der stadig?"-popup og nulstilling ved inaktivitet
- Titler i URL'en (fx `/exhibition/genbrugsbyen`, `/quiz/affaldsquiz`)
- Venlig fejlside, hvor Otto forklarer, hvis API'et ikke svarer
- REST API'er med CRUD, JWT på admin-endpoints, Scalar/OpenAPI, gateway (YARP) og Dapr-events
- Docker Compose med alle tre API'er, gateway, web og Redis
- Admin-sider (`/admin`) til udstillinger, quizzer, faktasider (tekst, billeder og videoer), startsidens knapper og administratorer
- Redis (standard) og MySQL (`Database:Provider`) virker for alle tre services
