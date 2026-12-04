namespace FactService.FacadeLib.Queries.DTOs
{
    // Ét trin i affaldshierarkiet. Pose er Ottos stilling: "Standing", "Waving" eller "Walking"
    public record WasteStepDto(string Title, string Icon, string Color, string Description,
                               string Example, string OttoTip, string Pose, bool Mirrored);
}
