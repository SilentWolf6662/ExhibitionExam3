using Microsoft.Extensions.DependencyInjection;
using Core.ApplicationLib.Handlers;
using Core.FacadeLib.Commands.Interfaces;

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

        services.AddScoped<ICreateAdministratorHandler, CreateAdministratorHandler>();
        services.AddScoped<ILoginAdministratorHandler, LoginAdministratorHandler>();
        services.AddScoped<IChangeAdministratorPasswordHandler, ChangeAdministratorPasswordHandler>();
        services.AddScoped<IChangeExhibitionThemeHandler, ChangeExhibitionThemeHandler>();
        services.AddScoped<IDeleteAdministratorHandler, DeleteAdministratorHandler>();
        services.AddScoped<Core.FacadeLib.Queries.Interfaces.IAdministratorQueries, AdministratorQueryHandler>();

        services.AddScoped<IRegisterHighscoresHandler, RegisterHighscoreHandler>();
        services.AddScoped<IResetHighscoresHandler, ResetHighscoresHandler>();

        return services;
    }
}
