namespace Exhibition.Web.Tests;

// Tester at titler bliver til pæne URL'er (fx /exhibition/genbrugsbyen)
public class SlugTest
{
    [Theory]
    [InlineData("Genbrugsbyen", "genbrugsbyen")]
    [InlineData("Mød Otto på RCV", "moed-otto-paa-rcv")] // Danske bogstaver skrives om
    [InlineData("Ærlig affaldsquiz", "aerlig-affaldsquiz")]
    [InlineData("  Affald & Genbrug!  ", "affald-genbrug")] // Tegn og mellemrum bliver til én bindestreg
    [InlineData("Hvad sker der med...?", "hvad-sker-der-med")] // Ingen bindestreg til sidst
    [InlineData("Café", "cafe")] // Accenter fjernes
    [InlineData("Quiz 2026", "quiz-2026")]
    public void From_Makes_Url_Friendly_Text(string title, string expected)
    {
        Assert.Equal(expected, Slug.From(title));
    }

    // Samme titel giver altid samme URL, så siderne kan finde id'et igen
    [Fact]
    public void From_Is_Stable()
    {
        Assert.Equal(Slug.From("Affaldsquiz"), Slug.From("Affaldsquiz"));
    }
}
