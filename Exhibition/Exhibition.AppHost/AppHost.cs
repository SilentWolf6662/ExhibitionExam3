#pragma warning disable ASPIRECOMPUTE003 // Container registry APIs are experimental

using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);

// --- Container registry (used by `aspire do push` in .github/workflows/build-and-push.yml) ---
var registryEndpoint = builder.AddParameterFromConfiguration("registryEndpoint", "REGISTRY_ENDPOINT");
var registryRepository = builder.AddParameterFromConfiguration("registryRepository", "REGISTRY_REPOSITORY");
var registry = builder.AddContainerRegistry("container-registry", registryEndpoint, registryRepository);

// --- Database: one Redis instance shared by all microservices ---
var db = builder.AddRedis("exhibitiondb")
    .WithDataVolume()
    .WithPersistence()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithRedisInsight();

// --- Microservices (each with a Dapr sidecar) ---
var coreApi = builder.AddProject<Projects.Core_Api>("coreapi")
    .WithReference(db)
    .WaitFor(db)
    .WithDaprSidecar(new DaprSidecarOptions { AppId = "coreapi" })
    .WithContainerRegistry(registry);

var quizApi = builder.AddProject<Projects.QuizService_Api>("quizapi")
    .WithReference(db)
    .WaitFor(db)
    .WithDaprSidecar(new DaprSidecarOptions { AppId = "quizapi" })
    .WithContainerRegistry(registry);

// --- API gateway (YARP) in front of the microservices ---
var gateway = builder.AddProject<Projects.Exhibition_Yarp>("gateway")
    .WithReference(coreApi)
    .WithReference(quizApi)
    .WaitFor(coreApi)
    .WaitFor(quizApi)
    .WithExternalHttpEndpoints()
    .WithContainerRegistry(registry);

// --- Frontend (Blazor WebAssembly) talks only to the gateway ---
builder.AddProject<Projects.Exhibition_Web>("web")
    .WithReference(gateway)
    .WaitFor(gateway)
    .WithExternalHttpEndpoints();

builder.Build().Run();
