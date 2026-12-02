namespace Exhibition.Web.Services
{
    // Ottos tre stillinger, én SVG til hver i wwwroot/ottoOdder
    public enum OttoPose
    {
        Standing,
        Waving,
        Walking
    }

    // Delt mellem sider og layout, så en side kan skjule Otto og bestemme, hvad han siger
    public class LayoutState
    {
        public bool ShowDecoration { get; private set; } = true;

        // Det Otto siger i taleboblen. null = ingen taleboble
        public string? OttoMessage { get; private set; }
        public OttoPose OttoPose { get; private set; } = OttoPose.Standing;

        // true = Otto vendes om, så han kigger den anden vej (og vinker med den anden hånd)
        public bool OttoMirrored { get; private set; }

        public event Action? Changed;

        public void SetDecoration(bool show)
        {
            ShowDecoration = show;
            Changed?.Invoke();
        }

        // Kaldes fra siderne, fx LayoutState.OttoSay("Rigtigt!", OttoPose.Waving)
        // mirrored er valgfri, så alle de andre sider bliver ved med at virke uændret
        public void OttoSay(string? message, OttoPose pose = OttoPose.Standing, bool mirrored = false)
        {
            OttoMessage = message;
            OttoPose = pose;
            OttoMirrored = mirrored;
            Changed?.Invoke();
        }
    }
}
