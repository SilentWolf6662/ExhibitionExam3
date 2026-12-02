using System.Text.RegularExpressions;

namespace Exhibition.Web;

public enum MediaKind
{
    None,
    Image,
    Video,
    YouTube,
}

/// <summary>
/// Finder ud af, hvad en medieboks' MediaUrl er, så den vises rigtigt:
/// et uploadet billede (data:image/...), et link til et billede, en videofil eller en YouTube-video.
/// Bruges både af admin-forhåndsvisningen og af faktasiden, så de altid viser det samme
/// </summary>
public static partial class MediaLink
{
    private static readonly string[] VideoExtensions = [".mp4", ".webm", ".ogg", ".mov", ".m4v"];

    public static MediaKind KindOf(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return MediaKind.None;

        url = url.Trim();

        if (url.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            return MediaKind.Image;

        if (url.StartsWith("data:video/", StringComparison.OrdinalIgnoreCase))
            return MediaKind.Video;

        if (YouTubeId(url) is not null)
            return MediaKind.YouTube;

        var path = url.Split('?', '#')[0];
        if (VideoExtensions.Any(e => path.EndsWith(e, StringComparison.OrdinalIgnoreCase)))
            return MediaKind.Video;

        return MediaKind.Image;
    }

    // Id'et fra youtube.com/watch?v=..., youtu.be/..., youtube.com/shorts/... eller /embed/...
    public static string? YouTubeId(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        var match = YouTubeRegex().Match(url.Trim());
        return match.Success ? match.Groups["id"].Value : null;
    }

    // YouTube uden cookies, så gæster ikke spores
    public static string? YouTubeEmbedUrl(string? url) =>
        YouTubeId(url) is { } id ? $"https://www.youtube-nocookie.com/embed/{id}?rel=0" : null;

    // Et uploadet billede ligger i selve teksten (data:...), et link peger på nettet
    public static bool IsUploaded(string? url) =>
        url?.StartsWith("data:", StringComparison.OrdinalIgnoreCase) == true;

    // Links skal starte med http(s), så fx "www.billede.dk/x.jpg" ikke tolkes som en sti på vores egen side.
    // Stier til web-appens egne filer (fx "/ottoOdder/OttoOdderWaving.svg" i demo-data) er også i orden
    public static bool IsValidLink(string? url)
    {
        url = url?.Trim();
        if (url is not null && url.StartsWith('/') && !url.StartsWith("//"))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
    }

    [GeneratedRegex(@"^(?:https?://)?(?:www\.|m\.)?(?:youtube\.com/(?:watch\?(?:.*&)?v=|shorts/|embed/|live/)|youtu\.be/)(?<id>[A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase)]
    private static partial Regex YouTubeRegex();
}
