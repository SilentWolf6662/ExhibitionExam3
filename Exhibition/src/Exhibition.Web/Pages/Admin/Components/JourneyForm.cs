using Exhibition.ContractsLib.Content;

namespace Exhibition.Web.Pages.Admin.Components
{
    // En ting på siden "Hvad sker der med...?", mens den rettes på admin-siden. Gemmes som MaterialJourneyContent
    public class JourneyForm
    {
        public string Name { get; set; } = "";
        public string Emoji { get; set; } = "";
        public List<JourneyLineForm> Lines { get; } = [];

        // Ny ting med én tom replik, så den kan gemmes, når teksten er skrevet
        public static JourneyForm Empty()
        {
            var form = new JourneyForm();
            form.Lines.Add(new JourneyLineForm());
            return form;
        }

        public static JourneyForm From(MaterialJourneyContent content)
        {
            var form = new JourneyForm { Name = content.Name, Emoji = content.Emoji };
            form.Lines.AddRange((content.Lines ?? []).Select(JourneyLineForm.From));
            return form;
        }

        public MaterialJourneyContent ToContent() =>
            new(Name, Emoji, Lines.Select(line => line.ToContent()).ToList());
    }
}
