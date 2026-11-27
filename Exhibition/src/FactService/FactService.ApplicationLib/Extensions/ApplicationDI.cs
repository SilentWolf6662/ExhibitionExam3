using FactService.ApplicationLib.Handlers;
using FactService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FactService.ApplicationLib.Extensions
{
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
        public static IServiceCollection AddFactServiceApplication(this IServiceCollection services)
        {
            services.AddScoped<ICreateFactPageHandler, CreateFactPageHandler>();
            services.AddScoped<IUpdateFactPageHandler, UpdateFactPageHandler>();
            services.AddScoped<IDeleteFactPageHandler, DeleteFactPageHandler>();
            //services.AddScoped<IAddFactPageExhibitionHandler, AddFactPageExhibitionHandler>();
            //services.AddScoped<IRemoveFactPageExhibitionHandler, RemoveFactPageExhibitionHandler>();

            //services.AddScoped<ICreateQuestionHandler, CreateQuestionHandler>();
            //services.AddScoped<IUpdateQuestionHandler, UpdateQuestionHandler>();
            //services.AddScoped<IDeleteQuestionHandler, DeleteQuestionHandler>();

            //services.AddScoped<ICreateAnswerOptionHandler, CreateAnswerOptionHandler>();
            //services.AddScoped<IUpdateAnswerOptionHandler, UpdateAnswerOptionHandler>();
            //services.AddScoped<IDeleteAnswerOptionHandler, DeleteAnswerOptionHandler>();

            //services.AddScoped<ICreatePlayerHandler, CreatePlayerHandler>();
            //services.AddScoped<IDeletePlayerHandler, DeletePlayerHandler>();

            return services;
        }
    }
}
