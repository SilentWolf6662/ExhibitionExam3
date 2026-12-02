namespace Exhibition.Yarp.Extensions;

/// <summary>
/// 
/// </summary>
public static class CorsDI
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <param name="policyName"></param>
    /// <returns></returns>
    public static IServiceCollection AddExhibitionCors(this IServiceCollection services, string policyName)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(policyName, policy =>
            {
                // Exhibition.Web (Blazor) - se src/Exhibition.Web/Properties/launchSettings.json
                // og web-containeren i docker-compose.yml (port 8081)
                policy.WithOrigins(
                    "https://localhost:7066",
                    "http://localhost:5271",
                    "http://localhost:8081")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
            });
        });

        return services;
    }
}