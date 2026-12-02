using Core.Api.Extensions;
using Core.ApplicationLib.Extensions;
using Core.InfrastructureLib.Extensions;
using Scalar.AspNetCore;
using System.Threading.RateLimiting;
using Shared.Exhibition.BuildingBlocksLib.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddDapr();

// Beskytter login mod gætteri: højst 10 forsøg pr. minut (svarer 429 Too Many Requests)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", _ => RateLimitPartition.GetFixedWindowLimiter("login", _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = 10,
        Window = TimeSpan.FromMinutes(1),
        QueueLimit = 0,
    }));
});
builder.Services.AddCoreApplication();
builder.AddCoreInfrastructure();

// JWT-login: tokenet læses fra "Authorization: Bearer" eller cookien "accessToken"
builder.Services.AddExhibitionAuthentication(builder);
builder.Services.AddAuthorization();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorOrigin", policy =>
    {
        // Replace with your Blazor app's origin (e.g. the URL where your Blazor app is running)
        policy.WithOrigins("https://localhost:7066")
              .AllowAnyHeader() // Allows headers like Content-Type  
              .AllowAnyMethod() // Allows HTTP methods (GET, POST, etc.)  
              .AllowCredentials(); // Access-Control-Allow-Credentials: true
    });
});

var app = builder.Build();

// Opretter tabellerne i MySQL ved opstart (gør intet når Redis bruges)
await app.ApplyCoreMigrationsAsync();

// Opretter den første admin fra konfigurationen, da oprettelse af admins via API'et kræver login
await app.SeedFirstAdministratorAsync();

// Demo-udstillinger og -highscores, når databasen er tom (slås fra med Seed:DemoData = false)
await app.SeedDemoDataAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Scalar UI på /scalar
}

// Dapr kalder Core over http under udvikling, så her må der ikke omdirigeres til https
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
// Dapr sender events pakket ind i "CloudEvents". Den her pakker dem ud, så controlleren får selve eventet
app.UseCloudEvents();

app.UseRateLimiter();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();
// Fortæller Dapr hvilke topics Core lytter på (læses fra [Topic]-attributterne)
app.MapSubscribeHandler();

app.UseCors("AllowBlazorOrigin");

app.Run();
