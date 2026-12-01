using Exhibition.Web;
using Exhibition.Web.ServiceInterfaces;
using Exhibition.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API'ets adresse (gatewayen) læses fra wwwroot/appsettings.json, så den kan skiftes uden at bygge igen.
// Services bruger relative stier, fx "api/exhibition"
var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Api:BaseUrl mangler i wwwroot/appsettings.json");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// Skærmens udstilling og inaktivitets-tid, se KioskSettings
var exhibitionId = builder.Configuration["Kiosk:ExhibitionId"]
    ?? throw new InvalidOperationException("Kiosk:ExhibitionId mangler i wwwroot/appsettings.json");
var idleSeconds = int.TryParse(builder.Configuration["Kiosk:IdleSeconds"], out var seconds) ? seconds : 90;
var promptSeconds = int.TryParse(builder.Configuration["Kiosk:PromptSeconds"], out var prompt) ? prompt : 15;
var minLoadingMs = int.TryParse(builder.Configuration["Kiosk:MinLoadingMilliseconds"], out var minLoading) ? minLoading : 0;
builder.Services.AddSingleton(new KioskSettings(Guid.Parse(exhibitionId), idleSeconds, promptSeconds, minLoadingMs));
builder.Services.AddRadzenComponents();

builder.Services.AddScoped<IExhibitionService, ExhibitionService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IAnswerOptionService, AnswerOptionService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IHighscoreService, HighscoreService>();

// Lader en side skjule dekorationen (Otto) i layoutet
builder.Services.AddScoped<LayoutState>();

await builder.Build().RunAsync();
