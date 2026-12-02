namespace Exhibition.Web.ServiceInterfaces
{
    // Ændringer af udstillinger. Læsning sker med IExhibitionService
    public interface IAdminExhibitionService
    {
        Task<Guid> CreateAsync(string title, string? description);
        Task UpdateAsync(Guid exhibitionId, string title, string? description);
        Task DeleteAsync(Guid exhibitionId);

        // Skærmens farvetema for udstillingen (se KioskThemes)
        Task SetThemeAsync(Guid exhibitionId, string theme);
    }
}
