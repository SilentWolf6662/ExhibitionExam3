using Microsoft.Extensions.DependencyInjection;
using QuizService.ApplicationLib.Handlers;
using QuizService.ApplicationLib.Queries;
using QuizService.FacadeLib.Commands.Interfaces;
using QuizService.FacadeLib.Queries.Interfaces;

namespace QuizService.ApplicationLib.Extensions;

/// <summary>
/// Registrerer Application-lagets handlers i DI-containeren
/// </summary>
public static class ApplicationDI
{
    /// <summary>
    /// Tilføjer alle command handlers fra QuizService.ApplicationLib
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddQuizServiceApplication(this IServiceCollection services)
    {
        services.AddScoped<ICreateQuizHandler, CreateQuizHandler>();
        services.AddScoped<IUpdateQuizHandler, UpdateQuizHandler>();
        services.AddScoped<IDeleteQuizHandler, DeleteQuizHandler>();
        services.AddScoped<ILinkQuizToExhibitionHandler, LinkQuizToExhibitionHandler>();
        services.AddScoped<IUnlinkQuizFromExhibitionHandler, UnlinkQuizFromExhibitionHandler>();
        services.AddScoped<ISetQuizPublishedHandler, SetQuizPublishedHandler>();
        services.AddScoped<IDiscardQuizChangesHandler, DiscardQuizChangesHandler>();
        services.AddScoped<IQuizContentQueries, QuizContentQueries>();

        services.AddScoped<ICreateQuestionHandler, CreateQuestionHandler>();
        services.AddScoped<IUpdateQuestionHandler, UpdateQuestionHandler>();
        services.AddScoped<IDeleteQuestionHandler, DeleteQuestionHandler>();

        services.AddScoped<ICreateAnswerOptionHandler, CreateAnswerOptionHandler>();
        services.AddScoped<IUpdateAnswerOptionHandler, UpdateAnswerOptionHandler>();
        services.AddScoped<IDeleteAnswerOptionHandler, DeleteAnswerOptionHandler>();

        services.AddScoped<ICreatePlayerHandler, CreatePlayerHandler>();
        services.AddScoped<IDeletePlayerHandler, DeletePlayerHandler>();

        services.AddScoped<ICreatePlayerAnswerHandler, CreatePlayerAnswerHandler>();

        services.AddScoped<IRestartPlayerHandler, RestartPlayerHandler>();
        return services;
    }
}
