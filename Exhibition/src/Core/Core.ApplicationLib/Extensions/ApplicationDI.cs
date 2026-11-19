using Core.ApplicationLib.Handlers;
using Core.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Core.ApplicationLib.Extensions;

/// <summary>
/// Registrerer Application-lagets handlers i DI-containeren
/// </summary>
public static class ApplicationDI
{
    /// <summary>
    /// Tilføjer alle command handlers fra Core.ApplicationLib
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddCoreApplication(this IServiceCollection services)
    {
        services.AddScoped<ICreateExhibitionHandler, CreateExhibitionHandler>();
        services.AddScoped<IUpdateExhibitionHandler, UpdateExhibitionHandler>();
        services.AddScoped<IDeleteExhibitionHandler, DeleteExhibitionHandler>();

        return services;
    }
}
