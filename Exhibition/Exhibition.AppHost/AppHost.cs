#pragma warning disable ASPIRECOMPUTE003 // Container registry APIs are experimental

using CommunityToolkit.Aspire.Hosting.Dapr;
using System.Collections.Immutable;

var builder = DistributedApplication.CreateBuilder(args);

// - Container registry (used by `aspire do push` in .github/workflows/build-and-push.yml) -

// Registry endpoint, ghcr.io, adressen af "serveren" som gemmer container images
var registryEndpoint = builder.AddParameterFromConfiguration("registryEndpoint", "REGISTRY_ENDPOINT"); 
// Registry repository, silentwolf6662/exhibitionExam3, er image navn/path til vores registry endpoint
var registryRepository = builder.AddParameterFromConfiguration("registryRepository", "REGISTRY_REPOSITORY"); 
// Kombinere endpoint og repository til en container registry, som kan bruges af microservices og gateway til at hente container images fra
var registry = builder.AddContainerRegistry("container-registry", registryEndpoint, registryRepository);

// - Database: one Redis instance shared by all microservices -
var db = builder.AddRedis("exhibitiondb")
    .WithDataVolume() // Data persistere i en datamappe oprettet til at holde data fra Redis-container (lav datamappen)
    .WithPersistence() // Data persistere selv hvis sessionen stopper og genstartes (skriv til datamappen)
    .WithLifetime(ContainerLifetime.Persistent) // Containeren slettes ikke (ved docker-compose down) og kan startes igen med `docker start exhibitiondb`
    .WithRedisInsight(); // Tilføjer RedisInsight (visuel web UI) til at se databasen

// - Core-database: "MySql" (standard) eller "Redis", skiftes i appsettings.json (Database:Provider) -
var coreDbProvider = builder.Configuration[key: "Database:Provider"] ?? "MySql";

// - JWT: samme indstillinger til begge API'er. Core.Api udsteder tokens, begge API'er validerer dem -
// Nøglen ligger i appsettings.Development.json (kun til udvikling). I produktion: user-secrets eller miljøvariabel
var jwtKey = builder.Configuration["Jwt:Key"]
    // Nøglen ligger i user secrets (ikke i git). Første gang på en ny maskine:
    //   dotnet user-secrets set "Jwt:Key" "<mindst 32 tilfældige tegn>" --project Exhibition.AppHost
    ?? throw new InvalidOperationException(
        "Jwt:Key mangler. Sæt den med: dotnet user-secrets set \"Jwt:Key\" \"<mindst 32 tilfældige tegn>\" --project Exhibition.AppHost");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "exhibition-core";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "exhibition-apis";
var jwtExpiresMinutes = builder.Configuration["Jwt:ExpiresMinutes"] ?? "60";

// - Første administrator: oprettes af coreApi ved opstart (oprettelse af admins kræver ellers login) -
// Adgangskoden er en secret parameter: sæt den med
//   dotnet user-secrets set Parameters:admin-password "<mindst 8 tegn>" project Exhibition.AppHost
// Mangler den, spørger Aspire-dashboardet efter den
var adminUsername = builder.AddParameter("admin-username", "admin");
var adminPassword = builder.AddParameter("admin-password", secret: true);

// - Dapr-komponenter (pub/sub) ligger som YAML i dapr/components. Stien er relativ til AppHost-mappen -
var daprResources = ImmutableHashSet.Create("../");

// - Microservices (each with a Dapr sidecar) -
var coreApi = builder.AddProject<Projects.Core_Api>("coreapi")
    .WithReference(db) // Projekt kan refererer til databasen
    .WaitFor(db) // Venter på at databasen er klar, før coreApi startes
    .WithEnvironment("Database__Provider", coreDbProvider) // Fortæller coreApi hvilken database den skal bruge
    .WithEnvironment("Jwt__Key", jwtKey) // Udsteder og validerer JWT'er
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WithEnvironment("Jwt__ExpiresMinutes", jwtExpiresMinutes)
    .WithEnvironment("Admin__Username", adminUsername) // Første admin, se AdministratorSeed i Core.Api
    .WithEnvironment("Admin__Password", adminPassword)
    .WithDaprSidecar(new DaprSidecarOptions
    {
        AppId = "coreapi",
        ResourcesPaths = daprResources // Kan kommunikere med andre microservices og modtage events via pub/sub
    })
    .WithContainerRegistry(registry); // Tilføjer container registry til coreApi, så registry kan hente coreApi container image

var quizApi = builder.AddProject<Projects.QuizService_Api>("quizapi")
    .WithReference(db) // Projekt kan refererer til databasen
    .WaitFor(db) // Venter på at databasen er klar, før coreApi startes
    .WithEnvironment("Database__Provider", coreDbProvider) // Fortæller coreApi hvilken database den skal bruge
    .WithEnvironment("Jwt__Key", jwtKey) // Validerer JWT'er fra Core.Api
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WithDaprSidecar(new DaprSidecarOptions
    {
        AppId = "quizapi",
        ResourcesPaths = daprResources // Kan sende events via pub/sub
    })
    .WithContainerRegistry(registry); // Tilføjer container registry til coreApi, så registry kan hente coreApi container image

var factApi = builder.AddProject<Projects.FactService_Api>("fact-api")
    .WithReference(db) // Projekt kan refererer til databasen
    .WaitFor(db) // Venter på at databasen er klar, før coreApi startes
    .WithEnvironment("Database__Provider", coreDbProvider) // Fortæller coreApi hvilken database den skal bruge
    .WithEnvironment("Jwt__Key", jwtKey) // Validerer JWT'er fra Core.Api
    .WithEnvironment("Jwt__Issuer", jwtIssuer)
    .WithEnvironment("Jwt__Audience", jwtAudience)
    .WithDaprSidecar(new DaprSidecarOptions { AppId = "fact-api" }) // Kan kommunikere med andre microservices via Dapr
    .WithContainerRegistry(registry); // Tilføjer container registry til coreApi, så registry kan hente coreApi container image


// MySQL startes kun når den bruges (altid, medmindre "Redis" er valgt som Provider i appsettings.json)
IResourceBuilder<MySqlDatabaseResource> coreDb;

if (!coreDbProvider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
{
    coreDb = builder.AddMySql("mysql")
        .WithDataVolume() // Data gemmes i et volume, så det overlever genstart
        .WithLifetime(ContainerLifetime.Persistent) // Containeren slettes ikke når AppHost stopper
        .AddDatabase("coredb"); // Databasen coreApi bruger (connection string "coredb")

    coreApi
        .WithReference(coreDb) // Projekt kan refererer til MySQL-databasen
        .WaitFor(coreDb); // Venter på at MySQL er klar, før coreApi startes

    quizApi
        .WithReference(coreDb) // Projekt kan refererer til MySQL-databasen
        .WaitFor(coreDb); // Venter på at MySQL er klar, før coreApi startes

    factApi
        .WithReference(coreDb) // Projekt kan refererer til MySQL-databasen
        .WaitFor(coreDb); // Venter på at MySQL er klar, før coreApi startes
}

// - API gateway (YARP) in front of the microservices -
var gateway = builder.AddProject<Projects.Exhibition_Yarp>("gateway")
    .WithReference(coreApi) // Projekt kan refererer til coreApi
    .WithReference(quizApi) // Projekt kan refererer til quizApi
    .WithReference(factApi) // Projekt kan refererer til factApi
    .WaitFor(coreApi) // Venter på at coreApi er klar, før gateway startes
    .WaitFor(quizApi) // Venter på at quizApi er klar, før gateway startes
    .WaitFor(factApi) // Venter på at factApi er klar, før gateway startes
    .WithExternalHttpEndpoints() // Markere HTTP endpoints som tilgængeligt eksternt, så den kan tilgås udefra
    .WithContainerRegistry(registry); // Tilføjer container registry til gateway, så registry kan hente gateway container image

// - Frontend (Blazor WebAssembly) talks only to the gateway -
// Endpoints er ikke proxied: Blazor WASM DevServer binder selv portene fra launchSettings (7066/5271),
// og hot reload (dotnet watch / aspire run) kræver direkte forbindelse til browseren
builder.AddProject<Projects.Exhibition_Web>("web")
    .WithEndpoint("https", e => e.IsProxied = false)
    .WithEndpoint("http", e => e.IsProxied = false)
    .WithReference(gateway) // Projekt kan refererer til gateway
    .WaitFor(gateway) // Venter på at gateway er klar, før web startes
    .WithExternalHttpEndpoints(); // Markere HTTP endpoints som tilgængeligt eksternt, så den kan tilgås udefra

builder.Build().Run();
