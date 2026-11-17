using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Tests;

// Inde i namespacet, så klassen Exhibition findes før namespacet Exhibition
using Core.DomainLib.Entities;

// Tester reglerne for FactBox. Den oprettes gennem Exhibition
public class FactboxTest
{
    // Faktaboks tilføjes til udstillingen
    [Fact]
    public void Create_FactBox()
    {
        var exhibition = new Exhibition("Affald og genbrug");

        var factBox = exhibition.AddFactBox("Pap", "Pap kan genanvendes op til 7 gange");

        Assert.NotNull(factBox);
        Assert.Single(exhibition.FactBoxes);
    }

    // Mellemrum fjernes fra titel og tekst
    [Fact]
    public void Create_FactBox_Trims_Text()
    {
        var exhibition = new Exhibition("Affald og genbrug");

        var factBox = exhibition.AddFactBox("  Pap  ", "  Kan genanvendes  ");

        Assert.NotEqual(Guid.Empty, factBox.Id);
        Assert.Equal("Pap", factBox.Title);
        Assert.Equal("Kan genanvendes", factBox.Content);
        Assert.Empty(factBox.SubFactBoxes);
    }

    // Både titel og tekst er påkrævet
    [Theory]
    [InlineData("", "Tekst")]
    [InlineData("Titel", "")]
    [InlineData("   ", "Tekst")]
    [InlineData("Titel", "   ")]
    public void Create_FactBox_Without_Title_Or_Content_Throws(string title, string content)
    {
        var exhibition = new Exhibition("Affald og genbrug");

        Assert.Throws<DomainException>(() => exhibition.AddFactBox(title, content));
        Assert.Empty(exhibition.FactBoxes);
    }

    // Admin kan rette teksten online
    [Fact]
    public void Update_FactBox()
    {
        var exhibition = new Exhibition("Affald og genbrug");
        var factBox = exhibition.AddFactBox("Pap", "Gammel tekst");

        exhibition.UpdateFactBox(factBox.Id, "Karton", "Ny tekst");

        Assert.Equal("Karton", factBox.Title);
        Assert.Equal("Ny tekst", factBox.Content);
    }

    // Kan ikke rette en faktaboks der ikke findes
    [Fact]
    public void Update_Unknown_FactBox_Throws()
    {
        var exhibition = new Exhibition("Affald og genbrug");

        Assert.Throws<DomainException>(() => exhibition.UpdateFactBox(Guid.NewGuid(), "Titel", "Tekst"));
    }

    // Faktaboks kan fjernes
    [Fact]
    public void Remove_FactBox()
    {
        var exhibition = new Exhibition("Affald og genbrug");
        var factBox = exhibition.AddFactBox("Pap", "Tekst");

        exhibition.RemoveFactBox(factBox.Id);

        Assert.Empty(exhibition.FactBoxes);
    }

    // Kan ikke fjerne en faktaboks der ikke findes
    [Fact]
    public void Remove_Unknown_FactBox_Throws()
    {
        var exhibition = new Exhibition("Affald og genbrug");

        Assert.Throws<DomainException>(() => exhibition.RemoveFactBox(Guid.NewGuid()));
    }

    // Finder den rigtige faktaboks
    [Fact]
    public void Get_FactBox()
    {
        var exhibition = new Exhibition("Affald og genbrug");
        var factBox = exhibition.AddFactBox("Pap", "Tekst");

        Assert.Same(factBox, exhibition.GetFactBox(factBox.Id));
    }

    // Kaster hvis faktaboksen ikke findes
    [Fact]
    public void Get_Unknown_FactBox_Throws()
    {
        var exhibition = new Exhibition("Affald og genbrug");

        Assert.Throws<DomainException>(() => exhibition.GetFactBox(Guid.NewGuid()));
    }
}
