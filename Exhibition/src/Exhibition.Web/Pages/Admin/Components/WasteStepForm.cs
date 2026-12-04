using Exhibition.ContractsLib.Content;

namespace Exhibition.Web.Pages.Admin.Components
{
    // Ét trin i affaldshierarkiet, mens det rettes på admin-siden.
    // En klasse (ikke en record), så felterne kan bindes til tekstfelter. Gemmes som WasteStepContent
    public class WasteStepForm
    {
        public string Title { get; set; } = "";
        public string Icon { get; set; } = "";
        public string Color { get; set; } = "#19763f";
        public string Description { get; set; } = "";
        public string Example { get; set; } = "";
        public string OttoTip { get; set; } = "";
        public string Pose { get; set; } = "Standing";
        public bool Mirrored { get; set; }

        public static WasteStepForm From(WasteStepContent content) => new()
        {
            Title = content.Title,
            Icon = content.Icon,
            Color = content.Color,
            Description = content.Description,
            Example = content.Example,
            OttoTip = content.OttoTip,
            Pose = content.Pose,
            Mirrored = content.Mirrored,
        };

        public WasteStepContent ToContent() =>
            new(Title, Icon, Color, Description, Example, OttoTip, Pose, Mirrored);
    }
}
