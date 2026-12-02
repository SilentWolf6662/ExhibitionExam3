# Økolariet – udstillingsskærm

Touchskærm til Økolariets udstillinger med quiz, faktasider, highscore og Otto Odder som guide, samt admin-sider, hvor personalet selv retter indholdet.

## Opbygning

| Del | Projekt | Rolle |
|---|---|---|
| Web (kiosk + admin) | `Exhibition.Web` | Blazor WebAssembly. Gæstesider på `/`, admin på `/admin` |
| Gateway | `Exhibition.Yarp` | Eneste indgang udefra. Sender `/api/...` videre til services |
| Core | `Core.Api` | Udstillinger, administratorer (JWT-login), highscore |
| QuizService | `QuizService.Api` | Quizzer, spørgsmål, spillere. Sender `quiz-completed` til Core via Dapr |
| FactService | `FactService.Api` | Faktasider med tekstbokse og billeder/video, startsidens fakta-knapper |
| AppHost | `Exhibition.AppHost` | .NET Aspire: starter det hele lokalt (Redis, MySQL, Dapr, services) |

Hver service er lagdelt: `Api` → `FacadeLib` (kontrakter) → `ApplicationLib` (handlers) → `DomainLib` (regler) og `InfrastructureLib` (Redis/EF Core).

## Kom i gang (lokalt med Aspire)

1. Krav: .NET 10 SDK, Docker Desktop og Dapr CLI (`dapr init`).
2. Første gang: sæt admin-adgangskoden (og evt. din egen JWT-nøgle):
   ```
   dotnet user-secrets set "Parameters:admin-password" "<mindst 8 tegn>" --project Exhibition/Exhibition.AppHost
   dotnet user-secrets set "Jwt:Key" "<mindst 32 tilfældige tegn>" --project Exhibition/Exhibition.AppHost
   ```
3. Start `Exhibition.AppHost` (Visual Studio eller `dotnet run --project Exhibition/Exhibition.AppHost`) og `Exhibition.Web`.
4. Kiosk: https://localhost:7066 · Admin: https://localhost:7066/admin (bruger `admin`).

Er databasen tom, opretter hver service demo-data (3 udstillinger, 3 quizzer, 3 faktasider). Slås fra med `Seed:DemoData: false`.

## Indstillinger

| Indstilling | Hvor | Betydning |
|---|---|---|
| `Database:Provider` | `Exhibition.AppHost/appsettings.json` | `Redis` (standard) eller `MySql`. MySQL-tabeller oprettes automatisk med migrationer |
| `Kiosk:ExhibitionId` | `Exhibition.Web/wwwroot/appsettings.json` | Skærmens standard-udstilling (kan skiftes pr. skærm i admin) |
| `Kiosk:IdleSeconds` / `PromptSeconds` | samme | "Er du der stadig?" efter 90 sek., nulstilling efter 15 sek. mere |
| `Kiosk:MinLoadingMilliseconds` | `appsettings.Development.json` (web) | Kun under udvikling: siderne venter 1,5 sek., så man kan se Otto gå |

## Docker

```
cp .env.example .env   # udfyld JWT_KEY og ADMIN_PASSWORD
docker compose up -d --build
```
Web: http://localhost:8081 · Gateway: http://localhost:8080. Billederne bygges også af GitHub Actions og hentes fra ghcr.io.

## Tests

```
dotnet test --solution Exhibition/Exhibition.slnx
```
xUnit v3, Moq og bUnit. FactService har endnu ingen testprojekt.

## Kendte begrænsninger (prototype)

- Uploadede billeder gemmes som tekst (base64) i databasen. Videoer indsættes som link (fx YouTube).
- Spillere slettes automatisk efter et døgn i Redis, ikke i MySQL.
- Admin-login gemmes i fanen (sessionStorage) og udløber efter 60 minutter.

Se `PROJEKT-GENNEMGANG.md` for åbne punkter og hvad der er rettet.
