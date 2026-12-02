using QuizService.Api.Extensions;
using QuizService.InfrastructureLib.Extensions;
using QuizService.ApplicationLib.Extensions;
using Scalar.AspNetCore;
using Shared.Exhibition.BuildingBlocksLib.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddQuizServiceApplication();
builder.AddQuizServiceInfrastructure();

// JWT-login: samme tokens som Core.Api udsteder (samme Jwt:Key, Issuer og Audience)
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

// Opretter/opdaterer tabellerne i MySQL ved opstart (gør intet når Redis bruges), som Core.Api
await app.ApplyQuizServiceMigrationsAsync();

// Demo-data, når databasen er tom (slås fra med Seed:DemoData = false)
await app.SeedDemoDataAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Scalar UI på /scalar
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.UseCors("AllowBlazorOrigin");

app.Run();
