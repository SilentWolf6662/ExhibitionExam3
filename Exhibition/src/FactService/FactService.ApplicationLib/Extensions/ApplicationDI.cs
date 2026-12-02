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
            services.AddScoped<ILinkFactPageToExhibitionHandler, LinkFactPageToExhibitionHandler>();
            services.AddScoped<IUnlinkFactPageFromExhibitionHandler, UnlinkFactPageFromExhibitionHandler>();
            services.AddScoped<ISetFactPageButtonHandler, SetFactPageButtonHandler>();

            services.AddScoped<ICreateFactBoxHandler, CreateFactBoxHandler>();
            services.AddScoped<IUpdateFactBoxHandler, UpdateFactBoxHandler>();
            services.AddScoped<IDeleteFactBoxHandler, DeleteFactBoxHandler>();

            //services.AddScoped<ICreateAnswerOptionHandler, CreateAnswerOptionHandler>();
            //services.AddScoped<IUpdateAnswerOptionHandler, UpdateAnswerOptionHandler>();
            //services.AddScoped<IDeleteAnswerOptionHandler, DeleteAnswerOptionHandler>();

            //services.AddScoped<ICreatePlayerHandler, CreatePlayerHandler>();
            //services.AddScoped<IDeletePlayerHandler, DeletePlayerHandler>();

            return services;
        }
    }
}
