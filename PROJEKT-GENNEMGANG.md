# Gennemgang af projektet – 1. december 2026 (opdateret)

Gennemgang af projektet sammenholdt med eksamensopgaven og Økolariets ønsker (Kirstines mail).
Løsningen bygger uden fejl og advarsler. Testene: **alle 92 består**, men 3 testprojekter har stadig ingen tests (se #13).

**Prioritet:** 🔴 Høj · 🟡 Mellem · 🟢 Lav

## Åbne punkter

| # | Område | Hvad | Type | Prioritet | Hvor |
|---|---|---|---|---|---|
| 1 | PO-ønske | Ingen admin-sider til at rette fakta, spørgsmål og svar online (API og JWT-login findes, men der er ingen login- eller admin-sider i web-appen) | Mangler | 🔴 | `Exhibition.Web` |
| 2 | PO-ønske | Ingen sammenligning med **alle** gæster (fx gennemsnit eller "du klarede dig bedre end X % af gæsterne"). Highscore viser kun top 10 | Mangler | 🔴 | `HighscoreController` + web |
| 13 | Tests | ApplicationLib- og Web-testprojekterne har **0 tests** (opgaven kræver relevante unit tests af forretningslogikken), og FactService har ingen tests | Mangler | 🔴 | `tests/` |
| 3 | PO-ønske | Resultatsiden viser "3 ud af 4", men ikke procent (procenten vises nu på highscore-siden) | Mangler | 🟡 | `QuizPage.razor` |
| 4 | Fakta | Faktasiden (Affaldshierarki) er en pladsholder, og web-appen har ingen service, der henter fra FactService | Mangler | 🟡 | `FactPage.razor`, `Services/` |
| 5 | Fakta | `MediaBoxController` er tom | Mangler | 🟢 | `FactService.Api` |
| 6 | Sider | "Mød Otto på RCV" og "Hvad sker der med...?" er pladsholdere | Mangler | 🟢 | `MeetOttoPage`, `MaterialJourneyPage` |
| 23 | Docker | Tjek efter næste push med GitHub Actions, at FactService-imaget hedder `fact-api` på ghcr.io (som i `docker-compose.yml`). Lokalt virker `docker compose up -d --build` uanset | Tjek | 🟢 | `docker-compose.yml` |
| 22 | Indstilling | `MinLoadingMilliseconds: 1500` er kun til demo (så man kan se Otto gå). Sæt til 0 før fremvisning | Husk | 🟢 | `wwwroot/appsettings.json` |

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

## Forslag til fordeling

- **Større opgaver:** #1 admin-sider, #2 sammenligning med alle gæster, #13 unit tests af handlers, #4 faktasiden
- **Mindre:** #3 procent på resultatsiden, #5 MediaBox, #6 de to pladsholdersider
- **Før fremvisning:** #22 og #23

## Det der virker

- Quiz med spørgsmål pr. quiz, svar bedømmes i QuizService (det rigtige svar sendes ikke til browseren)
- Highscore-side med podie, top 10, procent og fremhævning af gæstens egen score (også uden for top 10)
- Otto som guide i venstre side, der reagerer på rigtige og forkerte svar og skifter blødt mellem stillinger
- Startside med fire blobs, "Er du der stadig?"-popup og nulstilling ved inaktivitet
- Titler i URL'en (fx `/exhibition/genbrugsbyen`, `/quiz/affaldsquiz`)
- Venlig fejlside, hvor Otto forklarer, hvis API'et ikke svarer
- REST API'er med CRUD, JWT på admin-endpoints, Scalar/OpenAPI, gateway (YARP) og Dapr-events
- Docker Compose med alle tre API'er, gateway, web og Redis
