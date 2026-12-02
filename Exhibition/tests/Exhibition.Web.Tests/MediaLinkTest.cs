namespace Exhibition.Web.Tests;

// Tester at mediebokse vises som billede, video eller YouTube ud fra deres link
public class MediaLinkTest
{
    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", "dQw4w9WgXcQ")]
    [InlineData("https://youtu.be/dQw4w9WgXcQ", "dQw4w9WgXcQ")]
    [InlineData("https://youtube.com/shorts/dQw4w9WgXcQ", "dQw4w9WgXcQ")]
    [InlineData("https://m.youtube.com/watch?feature=share&v=dQw4w9WgXcQ", "dQw4w9WgXcQ")]
    [InlineData("youtube.com/watch?v=dQw4w9WgXcQ&t=30", "dQw4w9WgXcQ")]
    public void Finds_YouTube_Id(string url, string expected)
    {
        Assert.Equal(expected, MediaLink.YouTubeId(url));
        Assert.Equal(MediaKind.YouTube, MediaLink.KindOf(url));
    }

    [Theory]
    [InlineData("https://example.com/film.mp4", MediaKind.Video)]
    [InlineData("https://example.com/film.WEBM?x=1", MediaKind.Video)]
    [InlineData("https://example.com/billede.jpg", MediaKind.Image)]
    [InlineData("https://example.com/billede", MediaKind.Image)] // Ukendt endelse vises som billede
    [InlineData("data:image/jpeg;base64,AAAA", MediaKind.Image)]
    [InlineData("data:video/mp4;base64,AAAA", MediaKind.Video)]
    [InlineData("", MediaKind.None)]
    [InlineData(null, MediaKind.None)]
    public void Detects_Kind(string? url, MediaKind expected)
    {
        Assert.Equal(expected, MediaLink.KindOf(url));
    }

    // YouTube vises uden cookies
    [Fact]
    public void Embed_Url_Uses_NoCookie_Domain()
    {
        Assert.Equal("https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ?rel=0",
            MediaLink.YouTubeEmbedUrl("https://youtu.be/dQw4w9WgXcQ"));
    }

    [Theory]
    [InlineData("https://example.com/x.jpg", true)]
    [InlineData("www.example.com/x.jpg", false)]
    [InlineData("javascript:alert(1)", false)]
    [InlineData("", false)]
    [InlineData("/ottoOdder/OttoOdderWaving.svg", true)] // Web-appens egne filer (demo-data)
    [InlineData("//evil.example.com/x.jpg", false)]
    public void Only_Web_Links_Are_Valid(string url, bool expected)
    {
        Assert.Equal(expected, MediaLink.IsValidLink(url));
    }
}
