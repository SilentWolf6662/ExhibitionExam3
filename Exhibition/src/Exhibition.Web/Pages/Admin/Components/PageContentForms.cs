using System.Text.Json;

namespace Exhibition.Web.Pages.Admin.Components
{
    // Fælles hjælpere til admin-siderne for de faste sider
    public static class PageContentForms
    {
        // Ottos stillinger med danske navne til dropdown'en. Værdierne er dem, API'et forventer
        public static readonly IReadOnlyList<(string Value, string Text)> Poses =
        [
            ("Standing", "Står"),
            ("Waving", "Vinker"),
            ("Walking", "Går"),
        ];

        // Indholdet som tekst, så det kan sammenlignes med det sidst gemte ("Ikke gemt")
        public static string Snapshot(object content) => JsonSerializer.Serialize(content);

        // Flytter et element op (-1) eller ned (+1) i listen. Gør intet ved kanten
        public static void Move<T>(List<T> list, T item, int direction)
        {
            var index = list.IndexOf(item);
            var target = index + direction;
            if (index < 0 || target < 0 || target >= list.Count)
                return;

            (list[index], list[target]) = (list[target], list[index]);
        }
    }
}
