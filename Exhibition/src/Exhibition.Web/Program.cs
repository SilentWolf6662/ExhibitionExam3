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
// DraftHeaderHandler beder om kladden, når admin arbejder eller ser siden som gæst
builder.Services.AddScoped(sp => new HttpClient(new DraftHeaderHandler(
        sp.GetRequiredService<AdminPreview>(), sp.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>())
    {
        InnerHandler = new HttpClientHandler()
    })
{
    BaseAddress = new Uri(apiBaseUrl)
});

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
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IHighscoreService, HighscoreService>();
builder.Services.AddScoped<IFactPageService, FactPageService>();
builder.Services.AddScoped<IPageContentService, PageContentService>(); // Indholdet på de faste sider

// Admin-siderne (/admin): login-tilstand og kald der kræver JWT
builder.Services.AddScoped<AdminSession>();
builder.Services.AddScoped<AdminPreview>(); // "Se som gæst" husker admin-siden, man kom fra
builder.Services.AddScoped<AdminApi>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IAdminExhibitionService, AdminExhibitionService>();
builder.Services.AddScoped<IAdminQuizService, AdminQuizService>();
builder.Services.AddScoped<IAdminFactService, AdminFactService>();
builder.Services.AddScoped<IAdminPageContentService, AdminPageContentService>();

// Lader en side skjule dekorationen (Otto) i layoutet
builder.Services.AddScoped<LayoutState>();

// Den udstilling, der er valgt til denne skærm på admin-siden (gemt i browseren)
builder.Services.AddScoped<KioskScreenStore>();

var host = builder.Build();

// Skærmens valg læses før første side, så "Startside" og nulstilling peger det rigtige sted hen fra start
await host.Services.GetRequiredService<KioskScreenStore>().LoadAsync();

// Et admin-login fra før genindlæsning (F5) hentes igen, se AdminSession
await host.Services.GetRequiredService<AdminSession>().RestoreAsync();

await host.RunAsync();
