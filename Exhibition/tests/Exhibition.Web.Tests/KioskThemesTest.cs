namespace Exhibition.Web.Tests;

// Tester farvetemaerne, som admin vælger pr. udstilling, og som skærmen bruger
public class KioskThemesTest
{
    // Ukendt, tomt eller manglende tema giver standard-temaet, så skærmen aldrig mangler farver
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("findes-ikke")]
    public void Unknown_Theme_Falls_Back_To_Default(string? key)
    {
        Assert.Equal(KioskThemes.Default, KioskThemes.Get(key));
    }

    [Theory]
    [InlineData("hav", "Havblå")]
    [InlineData(" HAV ", "Havblå")] // Samme normalisering som domænet (små bogstaver, trimmet)
    [InlineData("solnedgang", "Solnedgang")]
    public void Finds_Theme_By_Key(string key, string expectedName)
    {
        Assert.Equal(expectedName, KioskThemes.Get(key).Name);
    }

    // Standard-temaet har samme nøgle som domænets standard (Core: Exhibition.DefaultTheme = "skov")
    [Fact]
    public void Default_Matches_Core_Default()
    {
        Assert.Equal("skov", KioskThemes.Default.Key);
    }

    // Radzens egne farver sættes også, så Radzen-knapper følger temaet
    [Fact]
    public void Css_Variables_Include_Kiosk_And_Radzen_Colors()
    {
        var theme = KioskThemes.Get("hav");

        var css = KioskThemes.CssVariables(theme);

        Assert.Contains($"--kiosk-theme: {theme.Main};", css);
        Assert.Contains($"--rz-primary: {theme.Main};", css);
        Assert.Contains("--rz-on-primary: #ffffff;", css);
    }

    // Nøglerne overholder domænets regel (små bogstaver, tal og bindestreg, højst 30 tegn)
    [Fact]
    public void All_Keys_Are_Valid_For_Core()
    {
        Assert.All(KioskThemes.All, t =>
        {
            Assert.InRange(t.Key.Length, 1, 30);
            Assert.Matches("^[a-z0-9-]+$", t.Key);
        });
        Assert.Equal(KioskThemes.All.Count, KioskThemes.All.Select(t => t.Key).Distinct().Count());
    }
}
