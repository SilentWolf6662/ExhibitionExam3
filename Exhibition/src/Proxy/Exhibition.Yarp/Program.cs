using Shared.Exhibition.BuildingBlocksLib.DependencyInjection;
using Exhibition.Yarp.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHealthChecks();

var corsPolicyName = "BlazorCors";
builder.Services.AddExhibitionCors(corsPolicyName);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("YARP"))
    .AddServiceDiscoveryDestinationResolver();

/*builder.Services.AddExhibitionAuthentication(builder);*/

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseCors(corsPolicyName);
/*app.UseAuthentication();
app.UseAuthorization();*/

app.MapHealthChecks("health");
app.MapReverseProxy();

app.Run();