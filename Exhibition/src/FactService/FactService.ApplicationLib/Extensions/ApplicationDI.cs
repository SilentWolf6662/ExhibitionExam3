using FactService.ApplicationLib.Handlers;
using FactService.ApplicationLib.Queries;
using FactService.FacadeLib.Commands.Interfaces;
using FactService.FacadeLib.Queries.Interfaces;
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
            services.AddScoped<ISetFactPageParentHandler, SetFactPageParentHandler>();
            services.AddScoped<ISetFactPagePublishedHandler, SetFactPagePublishedHandler>();
            services.AddScoped<IDiscardFactPageChangesHandler, DiscardFactPageChangesHandler>();
            services.AddScoped<IFactPageContentQueries, FactPageContentQueries>();

            services.AddScoped<ICreateFactBoxHandler, CreateFactBoxHandler>();
            services.AddScoped<IUpdateFactBoxHandler, UpdateFactBoxHandler>();
            services.AddScoped<IDeleteFactBoxHandler, DeleteFactBoxHandler>();

            services.AddScoped<ICreateMediaBoxHandler, CreateMediaBoxHandler>();
            services.AddScoped<IUpdateMediaBoxHandler, UpdateMediaBoxHandler>();
            services.AddScoped<IDeleteMediaBoxHandler, DeleteMediaBoxHandler>();

            // Indholdet på de faste sider (Affaldshierarki og "Hvad sker der med...?")
            services.AddScoped<ISaveWasteHierarchyHandler, SaveWasteHierarchyHandler>();
            services.AddScoped<ISaveMaterialJourneysHandler, SaveMaterialJourneysHandler>();
            services.AddScoped<IResetPageContentHandler, ResetPageContentHandler>();
            services.AddScoped<IDiscardPageContentDraftHandler, DiscardPageContentDraftHandler>();

            return services;
        }
    }
}
